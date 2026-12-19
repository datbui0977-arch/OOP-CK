using BankQueueSimulation.Application.Contracts;
using BankQueueSimulation.Domain.Models;

namespace BankQueueSimulation.Tests.TestDoubles;

/// <summary>Kho kịch bản giả: luôn trả kịch bản giờ thường, không đọc file.</summary>
public sealed class FakeConfigRepository : IConfigRepository
{
    public IReadOnlyList<string> ListAvailableScenarios() => new[] { "normal-hours.json" };

    public ScenarioConfig LoadScenario(string fileName) => TestScenarios.Normal();
}
