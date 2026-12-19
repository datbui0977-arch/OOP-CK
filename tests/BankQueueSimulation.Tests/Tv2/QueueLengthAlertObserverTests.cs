using BankQueueSimulation.Application.Coordination;
using BankQueueSimulation.Domain.Customers;
using BankQueueSimulation.Domain.Events;

namespace BankQueueSimulation.Tests.Tv2;

public class QueueLengthAlertObserverTests
{
    [Fact] // T2-15 (mở rộng Observer)
    public void AlertsOncePerCrossingAboveThreshold()
    {
        var segment = new CustomerSegment("REGULAR", "Phổ thông", 1.0, 10);
        var alert = new QueueLengthAlertObserver(threshold: 2);
        alert.OnSimulationStarted(TestScenarios.Normal(), 1);

        int[] queueLengths = { 1, 3, 4, 2, 3, 1 };
        for (int i = 0; i < queueLengths.Length; i++)
        {
            alert.OnEventProcessed(new ArrivalEvent(i, new Customer(i + 1, i + 1.0, segment)), queueLengths[i], 5);
        }

        Assert.Equal(2, alert.AlertCount);      // vượt ở t = 2 và lại vượt ở t = 5
        Assert.Equal(2.0, alert.FirstAlertTime);
        Assert.Equal(4, alert.PeakQueueLength);
        Assert.Single(alert.GetWarnings());
    }
}
