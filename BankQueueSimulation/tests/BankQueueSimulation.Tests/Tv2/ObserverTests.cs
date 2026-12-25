using BankQueueSimulation.Application.Coordination;
using BankQueueSimulation.Domain.Customers;
using BankQueueSimulation.Domain.Events;
using BankQueueSimulation.Domain.Models;

namespace BankQueueSimulation.Tests.Tv2;

public class ObserverTests
{
    private static readonly CustomerSegment Regular = new("REGULAR", "Phổ thông", 0.7, 10);
    private static readonly CustomerSegment Vip = new("VIP", "VIP", 0.3, 5);

    [Fact] // T2-10
    public void EventLog_RecordsEvents_AndClearsOnNewRun()
    {
        var log = new EventLogObserver();
        var scenario = TestScenarios.Normal();

        log.OnSimulationStarted(scenario, 1);
        log.OnEventProcessed(new ArrivalEvent(0, new Customer(1, 0.7, Regular)), queueLength: 0, busyCounters: 1);
        log.OnEventProcessed(new EndOfSimulationEvent(1, 480), queueLength: 0, busyCounters: 0);

        Assert.Equal(2, log.Entries.Count);
        Assert.Equal(0.7, log.Entries[0].Time);
        Assert.Equal("ĐẾN", log.Entries[0].Kind);
        Assert.Equal(1, log.Entries[0].BusyCounters);

        log.OnSimulationStarted(scenario, 2);
        Assert.Empty(log.Entries);
    }

    [Fact] // T2-11
    public void SlaMonitor_CountsViolationsPerSegment()
    {
        var monitor = new SlaMonitorObserver();
        monitor.OnSimulationStarted(TestScenarios.Normal(), 1);

        monitor.OnServiceStarted(new Customer(1, 0, Vip), "GDV-01", 2, 2);
        monitor.OnServiceStarted(new Customer(2, 0, Vip), "GDV-02", 6, 6);
        monitor.OnServiceStarted(new Customer(3, 0, Vip), "GDV-03", 7, 7);
        monitor.OnServiceStarted(new Customer(4, 0, Regular), "GDV-04", 12, 12);

        var stats = monitor.GetStatistics();
        var vip = stats.Single(s => s.SegmentCode == "VIP");
        var regular = stats.Single(s => s.SegmentCode == "REGULAR");
        Assert.Equal((3, 2), (vip.ServedCount, vip.ViolatedCount));
        Assert.Equal(2.0 / 3, vip.ViolationRate, 9);
        Assert.Equal(7.0, vip.MaxWait);
        Assert.Equal((1, 1), (regular.ServedCount, regular.ViolatedCount));
        Assert.Equal(2, monitor.GetWarnings().Count);
    }

    [Fact] // T2-12
    public void LoadMonitor_FlagsOnlyCountersAboveTheirTypeThreshold()
    {
        var scenario = TestScenarios.Normal();
        var teller = scenario.CounterTypes[0];   // ngưỡng 0,85
        var support = scenario.CounterTypes[1];  // ngưỡng 0,60
        var metrics = new SimulationMetrics(480, 1, 0, new Dictionary<string, int>(), 0, 0, 0, 0, 0.75, 0,
            Array.Empty<BankQueueSimulation.Domain.QueueRecords.ServiceRecord>(),
            new List<CounterUtilization>
            {
                new("GDV-01", teller, 0.80),
                new("HT-05", support, 0.65),
            });
        var monitor = new CounterLoadMonitorObserver();

        monitor.OnSimulationStarted(scenario, 1);
        monitor.OnSimulationCompleted(metrics);

        var warning = Assert.Single(monitor.Warnings);
        Assert.Equal("HT-05", warning.CounterCode);
        Assert.Equal(0.60, warning.Threshold);
    }
}
