namespace BankQueueSimulation.Domain.Events;

/// <summary>Hết thời lượng thí nghiệm T: bộ máy dừng và chốt biên dữ liệu (BR-04).</summary>
public sealed class EndOfSimulationEvent : DiscreteEvent
{
    public EndOfSimulationEvent(int eventId, double time) : base(eventId, time)
    {
    }

    public override string Kind => "HẾT GIỜ";

    protected override int Priority => 2;

    public override string Describe() => "Kết thúc phiên mô phỏng";

    public override void Dispatch(IEventHandler handler) => handler.HandleEndOfSimulation(this);
}
