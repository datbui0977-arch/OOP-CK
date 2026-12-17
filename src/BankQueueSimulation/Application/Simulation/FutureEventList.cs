using BankQueueSimulation.Domain.Events;

namespace BankQueueSimulation.Application.Simulation;

/// <summary>Danh sách sự kiện tương lai: luôn lấy ra sự kiện sớm nhất (thứ tự theo DiscreteEvent.CompareTo).</summary>
public sealed class FutureEventList
{
    private readonly PriorityQueue<DiscreteEvent, DiscreteEvent> _events = new();

    public int Count => _events.Count;

    public void Schedule(DiscreteEvent futureEvent)
    {
        ArgumentNullException.ThrowIfNull(futureEvent);
        _events.Enqueue(futureEvent, futureEvent);
    }

    public bool TryPopNext(out DiscreteEvent nextEvent)
    {
        if (_events.TryDequeue(out DiscreteEvent? found, out _))
        {
            nextEvent = found;
            return true;
        }
        nextEvent = null!;
        return false;
    }
}
