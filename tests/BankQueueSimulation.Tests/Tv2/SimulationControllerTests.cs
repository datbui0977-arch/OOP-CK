using BankQueueSimulation.Application.Contracts;
using BankQueueSimulation.Application.Coordination;
using BankQueueSimulation.Domain.Exceptions;
using BankQueueSimulation.Domain.Roles;
using BankQueueSimulation.Persistence;
using BankQueueSimulation.Tests.TestDoubles;

namespace BankQueueSimulation.Tests.Tv2;

public class SimulationControllerTests
{
    private static (SimulationController Controller, FakeSimulationRunner Runner) Create()
    {
        var runner = new FakeSimulationRunner();
        var sla = new SlaMonitorObserver();
        var controller = new SimulationController(new FakeConfigRepository(), new ScenarioValidator(), runner,
            new CsvReportExporter(new AppPaths(Path.GetTempPath())), new EventLogObserver(), sla,
            new IWarningProvider[] { sla });
        return (controller, runner);
    }

    [Fact] // T2-09
    public void Controller_EnforcesRolePermissions()
    {
        var (controller, runner) = Create();

        controller.SelectRole(new BranchManagerRole());
        controller.LoadScenario("normal-hours.json");
        controller.RunSimulation();
        controller.FindMinimumCounters();
        Assert.Throws<UnauthorizedRoleActionException>(() => controller.RunValidation());
        Assert.Throws<UnauthorizedRoleActionException>(() => controller.RunSensitivity(0.5, 1.0, 0.25));
        Assert.Throws<UnauthorizedRoleActionException>(() => controller.OverrideParameters(1.2, 0.25, 6, 480));
        Assert.Equal(2, runner.Calls); // hai lời gọi bị từ chối không chạm tới phân hệ TV1

        controller.SelectRole(new OperationsAnalystRole());
        Assert.Null(controller.CurrentScenario); // đổi vai trò thì phải nạp lại
        Assert.Throws<InvalidOperationException>(() => controller.RunValidation());
        controller.LoadScenario("normal-hours.json");
        controller.RunValidation();
        var changed = controller.OverrideParameters(1.2, 0.25, 6, 480);
        Assert.Equal(6, changed.CounterCount);
        Assert.Equal(6, changed.CounterTypes.Sum(t => t.Count));
        Assert.Equal(3, runner.Calls);
    }
}
