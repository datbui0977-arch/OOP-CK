using BankQueueSimulation.Application.Contracts;
using BankQueueSimulation.Domain.Counters;
using BankQueueSimulation.Domain.Events;
using BankQueueSimulation.Domain.Exceptions;
using BankQueueSimulation.Domain.Models;
using BankQueueSimulation.Domain.QueueRecords;

namespace BankQueueSimulation.Application.Simulation;

/// <summary>
/// Bộ máy mô phỏng sự kiện rời rạc M/M/c cho một phiên [0, T].
/// - Xử lý sự kiện qua đa hình (DiscreteEvent.Dispatch gọi lại Handle... của lớp này).
/// - Là Subject của mẫu Observer: báo tin cho các ISimulationObserver (TV2) mà không biết chúng làm gì.
/// - Khoảng thời gian ngẫu nhiên lấy từ chiến lược IDistribution (Strategy); khách và quầy do Factory của TV2 tạo.
/// Không kiểm tra BR-01 (ρ &lt; 1) ở đây để còn chạy được ca kiểm thử tất định; SimulationRunner kiểm tra.
/// </summary>
public sealed class SimulationEngine : IEventHandler
{
    private readonly ICounterFactory _counterFactory;
    private readonly ICustomerFactory _customerFactory;
    private readonly IDistribution _arrivalDistribution;
    private readonly IDistribution _serviceDistribution;
    private readonly List<ISimulationObserver> _observers;

    // Trạng thái của phiên đang chạy (dựng lại ở mỗi lần Run).
    private ScenarioConfig _scenario = null!;
    private Random _rng = null!;
    private SimulationClock _clock = null!;
    private FutureEventList _futureEvents = null!;
    private WaitingQueue _queue = null!;
    private IReadOnlyList<ServiceCounter> _counters = Array.Empty<ServiceCounter>();
    private ArrivalGenerator _arrivalGenerator = null!;
    private TimeWeightedStatistics _timeStats = null!;
    private List<QueueTicket> _startedTickets = new();
    private Dictionary<string, int> _arrivedBySegment = new();
    private int _nextEventId;
    private bool _ended;
    private bool _notify;

    public SimulationEngine(ICounterFactory counterFactory, ICustomerFactory customerFactory,
        IDistribution arrivalDistribution, IDistribution serviceDistribution,
        IEnumerable<ISimulationObserver> observers)
    {
        _counterFactory = counterFactory ?? throw new ArgumentNullException(nameof(counterFactory));
        _customerFactory = customerFactory ?? throw new ArgumentNullException(nameof(customerFactory));
        _arrivalDistribution = arrivalDistribution ?? throw new ArgumentNullException(nameof(arrivalDistribution));
        _serviceDistribution = serviceDistribution ?? throw new ArgumentNullException(nameof(serviceDistribution));
        _observers = (observers ?? throw new ArgumentNullException(nameof(observers))).ToList();
    }

    /// <summary>Tên phân phối thời gian phục vụ đang dùng (để hiển thị).</summary>
    public string ServiceDistributionName => _serviceDistribution.Name;

    /// <summary>
    /// Chạy một phiên. Cùng kịch bản và cùng <paramref name="seed"/> thì cùng kết quả.
    /// <paramref name="notifyObservers"/> = false khi chạy lặp nhiều phiên (UC-02) để không ghi nhật ký hàng chục nghìn dòng.
    /// </summary>
    public SimulationMetrics Run(ScenarioConfig scenario, int seed, bool notifyObservers = true)
    {
        ArgumentNullException.ThrowIfNull(scenario);
        if (!(scenario.ArrivalRate > 0) || !(scenario.ServiceRate > 0) || !(scenario.DurationMinutes > 0)
            || scenario.CounterCount < 1)
        {
            throw new InvalidQueueingParameterException("λ, μ, T phải > 0 và c phải >= 1");
        }

        Initialize(scenario, seed, notifyObservers);
        Notify(o => o.OnSimulationStarted(scenario, seed));

        ScheduleNextArrival();
        _futureEvents.Schedule(new EndOfSimulationEvent(NextEventId(), scenario.DurationMinutes));

        while (!_ended && _futureEvents.TryPopNext(out DiscreteEvent next))
        {
            // Cộng diện tích bậc thang của trạng thái cũ tới thời điểm sự kiện, rồi mới đổi trạng thái.
            _timeStats.Accumulate(next.Time, _queue.Count, BusyCount());
            _clock.AdvanceTo(next.Time);
            next.Dispatch(this);
            Notify(o => o.OnEventProcessed(next, _queue.Count, BusyCount()));
        }

        SimulationMetrics metrics = BuildMetrics(seed);
        Notify(o => o.OnSimulationCompleted(metrics));
        return metrics;
    }

    public void HandleArrival(ArrivalEvent arrival)
    {
        string code = arrival.Customer.Segment.Code;
        _arrivedBySegment[code] = _arrivedBySegment.TryGetValue(code, out int n) ? n + 1 : 1;

        QueueTicket ticket = _queue.IssueTicket(arrival.Customer);
        ServiceCounter? freeCounter = _counters.FirstOrDefault(c => !c.IsBusy);
        if (freeCounter is null)
        {
            _queue.Enqueue(ticket);
        }
        else
        {
            StartService(freeCounter, ticket);
        }

        ScheduleNextArrival();
    }

    public void HandleDeparture(DepartureEvent departure)
    {
        departure.Counter.CompleteService(_clock.Now);
        TryStartNextFromQueue(departure.Counter);
    }

    public void HandleEndOfSimulation(EndOfSimulationEvent end)
    {
        _ended = true;
        foreach (ServiceCounter counter in _counters)
        {
            counter.CloseAt(end.Time);
        }
    }

    private void Initialize(ScenarioConfig scenario, int seed, bool notifyObservers)
    {
        _scenario = scenario;
        _rng = new Random(seed);
        _clock = new SimulationClock();
        _futureEvents = new FutureEventList();
        _queue = new WaitingQueue();
        _counters = _counterFactory.CreateCounters(scenario).OrderBy(c => c.Number).ToList();
        if (_counters.Count != scenario.CounterCount)
        {
            throw new InvalidScenarioConfigException(
                $"Nhà máy tạo {_counters.Count} quầy nhưng kịch bản có c = {scenario.CounterCount}");
        }
        _arrivalGenerator = new ArrivalGenerator(_arrivalDistribution, _customerFactory, scenario, _rng);
        _timeStats = new TimeWeightedStatistics(scenario.DurationMinutes);
        _startedTickets = new List<QueueTicket>();
        _arrivedBySegment = new Dictionary<string, int>();
        _nextEventId = 0;
        _ended = false;
        _notify = notifyObservers;
    }

    /// <summary>Quầy vừa rảnh gọi ngay người đầu hàng, quầy không bỏ trống khi còn khách chờ.</summary>
    private void TryStartNextFromQueue(ServiceCounter counter)
    {
        if (!_queue.IsEmpty)
        {
            StartService(counter, _queue.DequeueFirst());
        }
    }

    private void StartService(ServiceCounter counter, QueueTicket ticket)
    {
        double now = _clock.Now;
        counter.StartService(ticket, now);
        _startedTickets.Add(ticket);

        double serviceTime = _serviceDistribution.Sample(_scenario.ServiceRate, _rng);
        _futureEvents.Schedule(new DepartureEvent(NextEventId(), now + serviceTime, counter, ticket.TicketNumber));

        double wait = ticket.WaitTime;
        Notify(o => o.OnServiceStarted(ticket.Customer, counter.Code, wait, now));
    }

    private void ScheduleNextArrival()
    {
        ArrivalEvent? next = _arrivalGenerator.GenerateNext(_clock.Now, NextEventId());
        if (next is not null)
        {
            _futureEvents.Schedule(next);
        }
    }

    private SimulationMetrics BuildMetrics(int seed)
    {
        double duration = _scenario.DurationMinutes;
        List<ServiceRecord> records = _startedTickets.Select(t => t.ToRecord()).ToList();
        List<ServiceRecord> completed = records.Where(r => r.IsCompleted).ToList();

        // BR-04: W̄q trên mọi khách đã được gọi vào quầy; W̄ chỉ trên khách đã rời quầy.
        double avgWq = records.Count == 0 ? 0 : records.Average(r => r.WaitTime);
        double avgW = completed.Count == 0 ? 0 : completed.Average(r => r.TimeInSystem ?? 0);

        List<CounterUtilization> counterStats = _counters
            .Select(c => new CounterUtilization(c.Code, c.Type, c.GetUtilization(duration)))
            .ToList();
        double avgRho = counterStats.Count == 0 ? 0 : counterStats.Average(s => s.Utilization);

        return new SimulationMetrics(duration, seed, _queue.IssuedCount,
            new Dictionary<string, int>(_arrivedBySegment), avgWq, _timeStats.AverageQueueLength, avgW,
            _timeStats.AverageNumberInSystem, avgRho, _queue.PeakLength, records, counterStats);
    }

    private int BusyCount() => _counters.Count(c => c.IsBusy);

    private int NextEventId() => _nextEventId++;

    private void Notify(Action<ISimulationObserver> action)
    {
        if (!_notify)
        {
            return;
        }
        foreach (ISimulationObserver observer in _observers)
        {
            action(observer);
        }
    }
}
