using BankQueueSimulation.Application.Simulation;
using BankQueueSimulation.Domain.Exceptions;

namespace BankQueueSimulation.Tests.Tv1;

public class ExponentialDistributionTests
{
    [Fact] // T1-04
    public void SampleMean_IsCloseToOneOverRate()
    {
        var dist = new ExponentialDistribution();
        var rng = new Random(42);
        const int n = 200_000;
        double sum = 0;
        for (int i = 0; i < n; i++)
        {
            double x = dist.Sample(0.25, rng);
            Assert.True(x >= 0);
            sum += x;
        }

        Assert.InRange(sum / n, 4.0 * 0.98, 4.0 * 1.02);
        Assert.Equal(4.0, dist.GetMean(0.25), 10);
        Assert.Throws<InvalidQueueingParameterException>(() => dist.Sample(0, rng));
    }
}
