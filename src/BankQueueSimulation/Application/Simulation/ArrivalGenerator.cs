using BankQueueSimulation.Application.Contracts;
using BankQueueSimulation.Domain.Events;
using BankQueueSimulation.Domain.Models;

namespace BankQueueSimulation.Application.Simulation;

/// <summary>
/// Bộ sinh khách đến của một phiên. Khoảng cách giữa hai khách lấy từ chiến lược IDistribution với tốc độ λ
/// (phân phối mũ ⇒ dòng đến Poisson); khách cụ thể do ICustomerFactory của TV2 tạo.
/// </summary>
public sealed class ArrivalGenerator
{
    private readonly IDistribution _interArrival;
    private readonly ICustomerFactory _customerFactory;
    private readonly ScenarioConfig _scenario;
    private readonly Random _rng;
    private int _nextCustomerId = 1;

    public ArrivalGenerator(IDistribution interArrival, ICustomerFactory customerFactory,
        ScenarioConfig scenario, Random rng)
    {
        _interArrival = interArrival ?? throw new ArgumentNullException(nameof(interArrival));
        _customerFactory = customerFactory ?? throw new ArgumentNullException(nameof(customerFactory));
        _scenario = scenario ?? throw new ArgumentNullException(nameof(scenario));
        _rng = rng ?? throw new ArgumentNullException(nameof(rng));
    }

    /// <summary>
    /// Sinh khách đến kế tiếp sau <paramref name="now"/>. Trả về null nếu khách đó đến sau T
    /// (ngoài phiên thí nghiệm nên không cần lên lịch).
    /// </summary>
    public ArrivalEvent? GenerateNext(double now, int eventId)
    {
        double arrivalTime = now + _interArrival.Sample(_scenario.ArrivalRate, _rng);
        if (arrivalTime > _scenario.DurationMinutes)
        {
            return null;
        }
        var customer = _customerFactory.CreateCustomer(_nextCustomerId, arrivalTime, _scenario, _rng);
        _nextCustomerId++;
        return new ArrivalEvent(eventId, customer);
    }
}
