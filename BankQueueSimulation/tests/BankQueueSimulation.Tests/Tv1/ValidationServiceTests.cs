using BankQueueSimulation.Application.Contracts;
using BankQueueSimulation.Application.Coordination;
using BankQueueSimulation.Application.Simulation;

namespace BankQueueSimulation.Tests.Tv1;

public class ValidationServiceTests
{
    [Fact] // T1-13
    public void ThirtyReplications_AreCloseToErlangC()
    {
        var engine = new SimulationEngine(new ScenarioCounterFactory(), new ScenarioCustomerFactory(),
            new ExponentialDistribution(), new ExponentialDistribution(), Array.Empty<ISimulationObserver>());
        var service = new ValidationService(engine, new ErlangCCalculator());

        var report = service.Validate(TestScenarios.Normal());

        Assert.Equal(30, report.Replications);
        Assert.Equal(5, report.Comparisons.Count);
        Assert.True(report.WqHalfWidth95 > 0);
        Assert.InRange(report.Comparisons[0].RelativeError, 0, 0.35); // W_q: phiên 8 giờ, sai lệch khởi động
        Assert.InRange(report.MeanRho, 0.75, 0.85);                    // ρ lý thuyết 0,8
    }
}
