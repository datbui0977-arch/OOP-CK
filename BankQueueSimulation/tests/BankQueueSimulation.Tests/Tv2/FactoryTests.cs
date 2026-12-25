using BankQueueSimulation.Application.Coordination;

namespace BankQueueSimulation.Tests.Tv2;

public class FactoryTests
{
    [Fact] // T2-06
    public void CustomerFactory_FollowsSegmentProportions()
    {
        var factory = new ScenarioCustomerFactory();
        var scenario = TestScenarios.Normal();
        var rng = new Random(7);
        const int n = 20_000;

        int vip = 0;
        for (int i = 1; i <= n; i++)
        {
            var customer = factory.CreateCustomer(i, i, scenario, rng);
            Assert.Equal(i, customer.Id);
            if (customer.Segment.Code == "VIP")
            {
                vip++;
            }
        }

        Assert.InRange((double)vip / n, 0.19, 0.21);
    }

    [Fact] // T2-07
    public void CounterFactory_BuildsCountersFromTypes()
    {
        var counters = new ScenarioCounterFactory().CreateCounters(TestScenarios.Normal());

        Assert.Equal(new[] { "GDV-01", "GDV-02", "GDV-03", "GDV-04", "HT-05" }, counters.Select(c => c.Code));
        Assert.Equal(new[] { 1, 2, 3, 4, 5 }, counters.Select(c => c.Number));
        Assert.Equal("SUPPORT", counters[4].Type.Code);
        Assert.All(counters, c => Assert.False(c.IsBusy));
    }
}
