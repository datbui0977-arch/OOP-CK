using BankQueueSimulation.Application.Coordination;
using BankQueueSimulation.Application.Simulation;
using BankQueueSimulation.Domain.Events;

namespace BankQueueSimulation.Tests.Tv1;

public class ArrivalGeneratorTests
{
    [Fact] // T1-08
    public void GeneratesIncreasingArrivals_AndStopsAfterHorizon()
    {
        var scenario = TestScenarios.Normal(durationMinutes: 60);
        var generator = new ArrivalGenerator(new ExponentialDistribution(), new ScenarioCustomerFactory(),
            scenario, new Random(3));

        double now = 0;
        int expectedId = 1;
        ArrivalEvent? next;
        while ((next = generator.GenerateNext(now, expectedId)) is not null)
        {
            Assert.True(next.Time > now);
            Assert.True(next.Time <= scenario.DurationMinutes);
            Assert.Equal(expectedId, next.Customer.Id);
            now = next.Time;
            expectedId++;
        }

        // λ = 1 khách/phút trong 60 phút: số khách phải hợp lý (Poisson trung bình 60).
        Assert.InRange(expectedId - 1, 30, 95);
    }
}
