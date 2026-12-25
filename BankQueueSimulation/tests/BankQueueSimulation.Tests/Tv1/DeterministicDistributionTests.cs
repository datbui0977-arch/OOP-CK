using BankQueueSimulation.Application.Contracts;
using BankQueueSimulation.Application.Coordination;
using BankQueueSimulation.Application.Simulation;

namespace BankQueueSimulation.Tests.Tv1;

public class DeterministicDistributionTests
{
    [Fact] // T1-14 (mở rộng Strategy)
    public void ConstantServiceTime_PlugsIntoEngineUnchanged()
    {
        var dist = new DeterministicDistribution();
        Assert.Equal(4.0, dist.Sample(0.25, new Random(1)), 12);

        // Cùng bộ máy, chỉ đổi chiến lược thời gian phục vụ: M/D/5 chờ ít hơn M/M/5 (W_q lý thuyết 2,2165).
        var engine = new SimulationEngine(new ScenarioCounterFactory(), new ScenarioCustomerFactory(),
            new ExponentialDistribution(), dist, Array.Empty<ISimulationObserver>());
        var report = new ValidationService(engine, new ErlangCCalculator()).Validate(TestScenarios.Normal());

        Assert.True(report.MeanWq < report.Theory.Wq);
    }
}
