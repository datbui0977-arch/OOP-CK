using BankQueueSimulation.Application.Coordination;
using BankQueueSimulation.Domain.Counters;
using BankQueueSimulation.Domain.Customers;
using BankQueueSimulation.Domain.Exceptions;
using BankQueueSimulation.Domain.Models;

namespace BankQueueSimulation.Tests.Tv2;

public class ScenarioValidatorTests
{
    private readonly ScenarioValidator _validator = new();

    [Fact] // T2-04
    public void ValidScenario_Passes()
    {
        var ex = Record.Exception(() => _validator.Validate(TestScenarios.Normal()));
        Assert.Null(ex);
    }

    [Fact] // T2-05
    public void ProportionsOrCountersNotAddingUp_AreRejected()
    {
        var segments = new List<CustomerSegment>
        {
            new("REGULAR", "Phổ thông", 0.6, 10),
            new("VIP", "VIP", 0.2, 5),
        };
        var types = new List<CounterType> { new("TELLER", "Giao dịch viên", 5, 0.85) };
        var badProportions = new ScenarioConfig("Sai p", 1.0, 0.25, 5, 480, segments, types, 2, 30, 1);
        var ex1 = Assert.Throws<InvalidScenarioConfigException>(() => _validator.Validate(badProportions));
        Assert.Contains("Σp_i", ex1.Message);

        var badCounters = TestScenarios.Normal();
        var wrongTotal = new ScenarioConfig("Sai c", 1.0, 0.25, 6, 480, badCounters.Segments,
            badCounters.CounterTypes, 2, 30, 1);
        var ex2 = Assert.Throws<InvalidScenarioConfigException>(() => _validator.Validate(wrongTotal));
        Assert.Contains("Σc_j", ex2.Message);
    }
}
