using BankQueueSimulation.Application.Simulation;

namespace BankQueueSimulation.Tests.Tv1;

public class SimulationClockTests
{
    [Fact] // T1-01
    public void AdvanceTo_MovesForward_AndRejectsGoingBack()
    {
        var clock = new SimulationClock();
        Assert.Equal(0, clock.Now);

        clock.AdvanceTo(3.5);
        clock.AdvanceTo(3.5); // cùng thời điểm vẫn hợp lệ
        Assert.Equal(3.5, clock.Now);

        Assert.Throws<InvalidOperationException>(() => clock.AdvanceTo(2.0));
    }
}
