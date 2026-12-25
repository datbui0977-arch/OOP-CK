using BankQueueSimulation.Domain.Exceptions;
using BankQueueSimulation.Domain.Roles;

namespace BankQueueSimulation.Tests.Tv2;

public class RoleTests
{
    [Fact] // T2-08
    public void Manager_IsRestricted_Analyst_IsNot()
    {
        UserRole manager = new BranchManagerRole();
        UserRole analyst = new OperationsAnalystRole();

        Assert.True(manager.CanPerform(UseCaseId.UC01RunSimulation));
        Assert.True(manager.CanPerform(UseCaseId.UC03FindMinimumCounters));
        Assert.False(manager.CanPerform(UseCaseId.UC02ValidateAgainstErlangC));
        Assert.False(manager.CanPerform(UseCaseId.UC04SensitivityAnalysis));
        var ex = Assert.Throws<UnauthorizedRoleActionException>(() => manager.EnsureCanEditRawParameters());
        Assert.Equal(manager.Name, ex.RoleName);

        foreach (UseCaseId uc in Enum.GetValues<UseCaseId>())
        {
            Assert.True(analyst.CanPerform(uc));
        }
        analyst.EnsureCanEditRawParameters();
    }
}
