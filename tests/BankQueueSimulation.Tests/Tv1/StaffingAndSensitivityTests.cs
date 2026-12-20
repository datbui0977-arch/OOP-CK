using BankQueueSimulation.Application.Simulation;
using BankQueueSimulation.Domain.Exceptions;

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
    public void Sensitivity_ScansRange_AndRejectsUnstableRange()
    {
        var analyzer = new SensitivityAnalyzer(new ErlangCCalculator());
        var scenario = TestScenarios.Normal();                // c = 5, μ = 0,25

        var points = analyzer.Analyze(scenario, lambdaMin: 0.5, lambdaMax: 1.0, lambdaStep: 0.25);

        Assert.Equal(new[] { 0.5, 0.75, 1.0 }, points.Select(p => p.ArrivalRate));
        Assert.Equal(0.4, points[0].Rho, 9);
        Assert.Equal(0.0796, points[0].Wq, 3);
        Assert.Equal(2.2165, points[2].Wq, 3);
        Assert.Equal(points[1].ArrivalRate * points[1].Wq, points[1].Lq, 9);   // Little: L_q = λ·W_q

        // BR-01: dải chạm λ = 1,25 (ρ = 1) bị từ chối toàn bộ.
        var ex = Assert.Throws<InvalidQueueingParameterException>(
            () => analyzer.Analyze(scenario, lambdaMin: 0.5, lambdaMax: 1.25, lambdaStep: 0.25));
        Assert.Contains("BR-01", ex.Message);
        Assert.Throws<InvalidQueueingParameterException>(() => analyzer.Analyze(scenario, 1.0, 0.5, 0.1));
    }
}
