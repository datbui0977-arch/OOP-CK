using BankQueueSimulation.Application.Contracts;
using BankQueueSimulation.Domain.Models;
using BankQueueSimulation.Domain.QueueRecords;

namespace BankQueueSimulation.Tests.TestDoubles;

/// <summary>
/// Bản giả của phân hệ TV1: TV2 kiểm thử bộ điều khiển mà không cần bộ máy thật
/// (minh họa ghép hai thành viên qua interface ISimulationRunner).
/// </summary>
public sealed class FakeSimulationRunner : ISimulationRunner
{
    public int Calls { get; private set; }

    public SimulationMetrics RunSingle(ScenarioConfig scenario)
    {
        Calls++;
        return new SimulationMetrics(scenario.DurationMinutes, scenario.BaseSeed, 0, new Dictionary<string, int>(),
            0, 0, 0, 0, 0, 0, Array.Empty<ServiceRecord>(), Array.Empty<CounterUtilization>());
    }

    public ValidationReport RunValidation(ScenarioConfig scenario)
    {
        Calls++;
        var theory = new AnalyticalResult(scenario.CounterCount, 0.8, 0.013, 0.554, 2.2, 2.2, 6.2, 6.2);
        return new ValidationReport(scenario.Replications, 2.2, 2.2, 6.2, 6.2, 0.8, 0.1, theory,
            Array.Empty<MetricComparison>());
    }

    public StaffingRecommendation FindMinimumCounters(ScenarioConfig scenario)
    {
        Calls++;
        return new StaffingRecommendation(scenario.CounterCount, scenario.TargetMaxWaitMinutes,
            Array.Empty<StaffingOption>());
    }

    public IReadOnlyList<SensitivityPoint> RunSensitivity(ScenarioConfig scenario, double lambdaMin, double lambdaMax,
        double lambdaStep)
    {
        Calls++;
        return Array.Empty<SensitivityPoint>();
    }
}
