using BankQueueSimulation.Domain.Counters;
using BankQueueSimulation.Domain.Customers;
using BankQueueSimulation.Domain.Exceptions;

namespace BankQueueSimulation.Tests.Tv2;

public class CustomerAndCounterTypeTests
{
    [Fact] // T2-01
    public void Segment_ViolatesSlaOnlyAboveThreshold()
    {
        var vip = new CustomerSegment("VIP", "VIP", 0.2, 5);

        Assert.False(vip.IsSlaViolated(4.9));
        Assert.False(vip.IsSlaViolated(5.0)); // bằng ngưỡng: chưa vi phạm
        Assert.True(vip.IsSlaViolated(5.01));
        Assert.Throws<InvalidScenarioConfigException>(() => new CustomerSegment("X", "X", 1.5, 5));
        Assert.Throws<InvalidScenarioConfigException>(() => new CustomerSegment("X", "X", 0.5, 0));
    }

    [Fact] // T2-02
    public void CounterType_OverloadedOnlyAboveThreshold()
    {
        var support = new CounterType("SUPPORT", "Quầy hỗ trợ", 1, 0.60, "HT");

        Assert.False(support.IsOverloaded(0.60));
        Assert.True(support.IsOverloaded(0.61));
        Assert.Equal("HT", support.CodePrefix);
        Assert.Equal(3, support.WithCount(3).Count);
        Assert.Throws<InvalidScenarioConfigException>(() => new CounterType("T", "T", 1, 1.0));
        Assert.Throws<InvalidScenarioConfigException>(() => new CounterType("T", "T", -1, 0.8));
    }
}
