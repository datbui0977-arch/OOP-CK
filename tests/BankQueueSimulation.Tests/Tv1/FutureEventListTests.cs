using BankQueueSimulation.Application.Simulation;
using BankQueueSimulation.Domain.Counters;
using BankQueueSimulation.Domain.Customers;
using BankQueueSimulation.Domain.Events;

namespace BankQueueSimulation.Tests.Tv1;

public class FutureEventListTests
{
    [Fact] // T1-02
    public void PopsByTime_ThenDepartureBeforeArrivalBeforeEnd()
    {
        var segment = new CustomerSegment("REGULAR", "Phổ thông", 1.0, 10);
        var counter = new ServiceCounter(1, "Q-01", new CounterType("TELLER", "Giao dịch viên", 1, 0.85));
        var list = new FutureEventList();

        list.Schedule(new EndOfSimulationEvent(0, 5.0));
        list.Schedule(new ArrivalEvent(1, new Customer(1, 5.0, segment)));
        list.Schedule(new DepartureEvent(2, 5.0, counter, 1));
        list.Schedule(new ArrivalEvent(3, new Customer(2, 1.0, segment)));

        var order = new List<string>();
        while (list.TryPopNext(out DiscreteEvent e))
        {
            order.Add($"{e.Time}:{e.GetType().Name}");
        }

        Assert.Equal(new[] { "1:ArrivalEvent", "5:DepartureEvent", "5:ArrivalEvent", "5:EndOfSimulationEvent" }, order);
    }
}
