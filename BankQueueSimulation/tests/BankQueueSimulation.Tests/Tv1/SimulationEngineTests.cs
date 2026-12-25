using BankQueueSimulation.Application.Contracts;
using BankQueueSimulation.Application.Coordination;
using BankQueueSimulation.Application.Simulation;
using BankQueueSimulation.Tests.TestDoubles;

namespace BankQueueSimulation.Tests.Tv1;

public class SimulationEngineTests
{
    [Fact] // T1-09
    public void DeterministicRun_MatchesHandCalculation()
    {
        // Khách đến ở t = 1, 2, 3, 4; mỗi khách phục vụ 1,5 phút; 1 quầy; T = 4,5.
        // Rời quầy ở 2,5 và 4,0 (sự kiện rời ở t = 4 xử lý trước khách đến ở t = 4).
        var scenario = TestScenarios.Single(arrivalRate: 1.0, serviceRate: 1 / 1.5, counterCount: 1, durationMinutes: 4.5);
        var engine = new SimulationEngine(new ScenarioCounterFactory(), new ScenarioCustomerFactory(),
            new FixedDistribution(1.0), new FixedDistribution(1.5), Array.Empty<ISimulationObserver>());

        var m = engine.Run(scenario, seed: 1, notifyObservers: false);

        Assert.Equal(4, m.ArrivedCount);
        Assert.Equal(3, m.StartedCount);
        Assert.Equal(2, m.CompletedCount);
        Assert.Equal(0.5, m.AvgWaitInQueue, 9);        // (0 + 0,5 + 1,0) / 3
        Assert.Equal(1.75, m.AvgTimeInSystem, 9);      // (1,5 + 2,0) / 2
        Assert.Equal(2.0 / 4.5, m.AvgQueueLength, 9);  // chờ 1 người trong [2;2,5], [3;4], [4;4,5]
        Assert.Equal(3.5 / 4.5, m.AvgUtilization, 9);  // bận từ 1 tới 4,5
        Assert.Equal(5.5 / 4.5, m.AvgNumberInSystem, 9);
    }

    [Fact] // T1-10
    public void SameSeed_GivesSameResult_DifferentSeed_Differs()
    {
        var scenario = TestScenarios.Normal();
        var engine = new SimulationEngine(new ScenarioCounterFactory(), new ScenarioCustomerFactory(),
            new ExponentialDistribution(), new ExponentialDistribution(), Array.Empty<ISimulationObserver>());

        var a = engine.Run(scenario, 2026);
        var b = engine.Run(scenario, 2026);
        var c = engine.Run(scenario, 2027);

        Assert.Equal(a.ArrivedCount, b.ArrivedCount);
        Assert.Equal(a.AvgWaitInQueue, b.AvgWaitInQueue);
        Assert.Equal(a.AvgUtilization, b.AvgUtilization);
        Assert.NotEqual(a.AvgWaitInQueue, c.AvgWaitInQueue);
        Assert.Equal(5, a.CounterStats.Count);
    }
}
