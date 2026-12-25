using BankQueueSimulation.Domain.Customers;

namespace BankQueueSimulation.Domain.Events;

/// <summary>Khách bước vào phòng giao dịch và lấy số.</summary>
public sealed class ArrivalEvent : DiscreteEvent
{
    public ArrivalEvent(int eventId, Customer customer)
        : base(eventId, (customer ?? throw new ArgumentNullException(nameof(customer))).ArrivalTime)
    {
        Customer = customer;
    }

    public Customer Customer { get; }

    public override string Kind => "ĐẾN";

    protected override int Priority => 1;

    public override string Describe() => $"Khách {Customer} đến lấy số";

    public override void Dispatch(IEventHandler handler) => handler.HandleArrival(this);
}
