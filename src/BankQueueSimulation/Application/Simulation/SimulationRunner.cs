using BankQueueSimulation.Application.Contracts;
using BankQueueSimulation.Domain.Exceptions;
using BankQueueSimulation.Domain.Models;

namespace BankQueueSimulation.Application.Simulation;

/// <summary>
/// Mặt tiền của phân hệ TV1 (cài đặt ISimulationRunner). Kiểm tra BR-01 trước mọi lần chạy
/// rồi giao việc cho bộ máy (UC-01), dịch vụ kiểm chứng (UC-02), bộ định biên (UC-03) và bộ khảo sát độ nhạy (UC-04).
/// </summary>
public sealed class SimulationRunner : ISimulationRunner
{
    private readonly SimulationEngine _engine;
    private readonly ErlangCCalculator _calculator;
    private readonly ValidationService _validation;
    private readonly StaffingPlanner _planner;
    private readonly SensitivityAnalyzer _sensitivity;

    public SimulationRunner(SimulationEngine engine, ErlangCCalculator calculator)
    {
        _engine = engine ?? throw new ArgumentNullException(nameof(engine));
        _calculator = calculator ?? throw new ArgumentNullException(nameof(calculator));
        _validation = new ValidationService(engine, calculator);
        _planner = new StaffingPlanner(calculator);
        _sensitivity = new SensitivityAnalyzer(calculator);
    }

    public SimulationMetrics RunSingle(ScenarioConfig scenario)
    {
        ArgumentNullException.ThrowIfNull(scenario);
        _calculator.EnsureStable(scenario.ArrivalRate, scenario.ServiceRate, scenario.CounterCount);
        return _engine.Run(scenario, scenario.BaseSeed, notifyObservers: true);
    }

    public ValidationReport RunValidation(ScenarioConfig scenario)
    {
        ArgumentNullException.ThrowIfNull(scenario);
        _calculator.EnsureStable(scenario.ArrivalRate, scenario.ServiceRate, scenario.CounterCount);
        if (scenario.Replications < 2)
        {
            throw new InvalidQueueingParameterException("Số phiên lặp R phải >= 2");
        }
        return _validation.Validate(scenario);
    }

    public StaffingRecommendation FindMinimumCounters(ScenarioConfig scenario)
    {
        ArgumentNullException.ThrowIfNull(scenario);
        return _planner.FindMinimumCounters(scenario.ArrivalRate, scenario.ServiceRate, scenario.TargetMaxWaitMinutes);
    }

    public IReadOnlyList<SensitivityPoint> RunSensitivity(ScenarioConfig scenario, double lambdaMin, double lambdaMax,
        double lambdaStep)
    {
        ArgumentNullException.ThrowIfNull(scenario);
        return _sensitivity.Analyze(scenario, lambdaMin, lambdaMax, lambdaStep);
    }
}
