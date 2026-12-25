using BankQueueSimulation.Application.Contracts;
using BankQueueSimulation.Application.Coordination;
using BankQueueSimulation.Application.Simulation;

namespace BankQueueSimulation.Tests.Tv1;

public class StaffingAndSensitivityTests
{
    [Fact] // T1-11
    public void PeakHours_NeedEightCounters()
    {
        var planner = new StaffingPlanner(new ErlangCCalculator());

        var plan = planner.FindMinimumCounters(arrivalRate: 1.6, serviceRate: 0.25, targetMaxWait: 2.0);

        Assert.Equal(8, plan.MinimumCounters);               // c = 7: Wq ≈ 5,05 > 2; c = 8: Wq ≈ 1,14
        Assert.Equal(7, plan.Options[0].CounterCount);       // bắt đầu từ ⌊6,4⌋ + 1
        Assert.False(plan.Options[0].MeetsTarget);
        Assert.Equal(1.1441, plan.Options[1].TheoreticalWq, 3);
        Assert.Equal(10, plan.Options[^1].CounterCount);     // tới c_min + 2
    }

    [Fact] // T1-12
    public void Sensitivity_MarksUnstablePoints()
    {
        var engine = new SimulationEngine(new ScenarioCounterFactory(), new ScenarioCustomerFactory(),
            new ExponentialDistribution(), new ExponentialDistribution(), Array.Empty<ISimulationObserver>());
        var analyzer = new SensitivityAnalyzer(engine, new ErlangCCalculator());

        var points = analyzer.Analyze(TestScenarios.Normal(), new[] { 0.5, 1.25 });

        Assert.True(points[0].IsStable);
        Assert.Equal(0.0796, points[0].TheoreticalWq, 3);
        Assert.False(double.IsNaN(points[0].SimulatedWq));
        Assert.False(points[1].IsStable);                    // ρ = 1
        Assert.True(double.IsNaN(points[1].TheoreticalWq));
    }
}
