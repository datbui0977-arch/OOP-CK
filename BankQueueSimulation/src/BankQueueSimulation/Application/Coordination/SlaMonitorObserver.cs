using BankQueueSimulation.Application.Contracts;
using BankQueueSimulation.Domain.Customers;
using BankQueueSimulation.Domain.Events;
using BankQueueSimulation.Domain.Models;

namespace BankQueueSimulation.Application.Coordination;

/// <summary>
/// ConcreteObserver: theo dõi SLA theo phân khúc (BR-06). Mỗi lần một khách được gọi vào quầy,
/// hỏi chính phân khúc của khách xem thời gian chờ có vượt ngưỡng không.
/// </summary>
public sealed class SlaMonitorObserver : ISimulationObserver, IWarningProvider
{
    private readonly Dictionary<string, Tally> _tallies = new();
    private readonly List<string> _segmentOrder = new();

    public void OnSimulationStarted(ScenarioConfig scenario, int seed)
    {
        _tallies.Clear();
        _segmentOrder.Clear();
    }

    public void OnEventProcessed(DiscreteEvent processedEvent, int queueLength, int busyCounters)
    {
    }

    public void OnServiceStarted(Customer customer, string counterCode, double waitMinutes, double now)
    {
        CustomerSegment segment = customer.Segment;
        if (!_tallies.TryGetValue(segment.Code, out Tally? tally))
        {
            tally = new Tally(segment);
            _tallies[segment.Code] = tally;
            _segmentOrder.Add(segment.Code);
        }
        tally.Served++;
        tally.TotalWait += waitMinutes;
        tally.MaxWait = Math.Max(tally.MaxWait, waitMinutes);
        if (segment.IsSlaViolated(waitMinutes))
        {
            tally.Violated++;
        }
    }

    public void OnSimulationCompleted(SimulationMetrics metrics)
    {
    }

    public IReadOnlyList<SegmentSlaStatistics> GetStatistics() =>
        _segmentOrder.Select(code => _tallies[code]).Select(t => new SegmentSlaStatistics(
            t.Segment.Code, t.Segment.DisplayName, t.Segment.SlaMaxWaitMinutes, t.Served, t.Violated,
            t.Served == 0 ? 0 : t.TotalWait / t.Served, t.MaxWait)).ToList();

    public IReadOnlyList<string> GetWarnings() =>
        GetStatistics().Where(s => s.ViolatedCount > 0)
            .Select(s => $"SLA {s.DisplayName}: {s.ViolatedCount}/{s.ServedCount} khách chờ quá {s.SlaMaxWaitMinutes:0.#} phút ({s.ViolationRate:P1})")
            .ToList();

    private sealed class Tally
    {
        public Tally(CustomerSegment segment) => Segment = segment;

        public CustomerSegment Segment { get; }

        public int Served { get; set; }

        public int Violated { get; set; }

        public double TotalWait { get; set; }

        public double MaxWait { get; set; }
    }
}
