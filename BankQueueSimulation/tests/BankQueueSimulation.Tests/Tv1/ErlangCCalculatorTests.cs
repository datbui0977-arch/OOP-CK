using BankQueueSimulation.Application.Simulation;
using BankQueueSimulation.Domain.Exceptions;

namespace BankQueueSimulation.Tests.Tv1;

public class ErlangCCalculatorTests
{
    private readonly ErlangCCalculator _calc = new();

    [Fact] // T1-05
    public void NormalHours_MatchesHandCalculation()
    {
        var r = _calc.Compute(1.0, 0.25, 5);

        Assert.Equal(0.8, r.Rho, 6);
        Assert.Equal(0.01299, r.EmptyProbability, 4);
        Assert.Equal(0.5541, r.WaitProbability, 3);
        Assert.Equal(2.2165, r.Wq, 3);
        Assert.Equal(2.2165, r.Lq, 3);
        Assert.Equal(6.2165, r.W, 3);
    }

    [Fact] // T1-06
    public void SingleServer_ReducesToMM1()
    {
        var r = _calc.Compute(0.5, 1.0, 1);

        Assert.Equal(0.5, r.EmptyProbability, 9);
        Assert.Equal(0.5, r.Lq, 9);
        Assert.Equal(1.0, r.Wq, 9);
        Assert.Equal(2.0, r.W, 9);
    }

    [Fact] // T1-07
    public void UnstableSystem_IsRejected()
    {
        Assert.Throws<InvalidQueueingParameterException>(() => _calc.Compute(1.25, 0.25, 5)); // ρ = 1
        Assert.Throws<InvalidQueueingParameterException>(() => _calc.EnsureStable(2.0, 0.25, 5)); // ρ > 1
        Assert.Throws<InvalidQueueingParameterException>(() => _calc.EnsureStable(1.0, 0.25, 0));
    }
}
