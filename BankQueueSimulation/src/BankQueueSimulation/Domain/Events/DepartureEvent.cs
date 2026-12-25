using BankQueueSimulation.Domain.Counters;

namespace BankQueueSimulation.Domain.Events;

/// <summary>Một quầy phục vụ xong, khách rời đi.</summary>
public sealed class DepartureEvent : DiscreteEvent
{
    public DepartureEvent(int eventId, double time, ServiceCounter counter, int ticketNumber) : base(eventId, time)
    {
        Counter = counter ?? throw new ArgumentNullException(nameof(counter));
        TicketNumber = ticketNumber;
    }

    /// <summary>Quầy vừa phục vụ xong.</summary>
    public ServiceCounter Counter { get; }

    public int TicketNumber { get; }

    public override string Kind => "RỜI";

    protected override int Priority => 0;

    public override string Describe() => $"Phiếu {TicketNumber} rời quầy {Counter.Code}";

    public override void Dispatch(IEventHandler handler) => handler.HandleDeparture(this);
}
