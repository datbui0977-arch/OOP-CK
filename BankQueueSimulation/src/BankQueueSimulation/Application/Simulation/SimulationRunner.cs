using BankQueueSimulation.Application.Contracts;
using BankQueueSimulation.Domain.Exceptions;
using BankQueueSimulation.Domain.Models;

namespace BankQueueSimulation.Application.Simulation;

/// <summary>
/// Mặt tiền của phân hệ TV1 (cài đặt ISimulationRunner). Kiểm tra BR-01 trước mọi lần chạy
/// rồi giao việc cho bộ máy, dịch vụ kiểm chứng, bộ định biên và bộ khảo sát độ nhạy.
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
        _sensitivity = new SensitivityAnalyzer(engine, calculator);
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
        StaffingRecommendation plan = _planner.FindMinimumCounters(
            scenario.ArrivalRate, scenario.ServiceRate, scenario.TargetMaxWaitMinutes);

        // Đối chiếu thêm: một phiên mô phỏng với c_min quầy.
        ScenarioConfig atMinimum = scenario.WithParameters(scenario.ArrivalRate, scenario.ServiceRate,
            plan.MinimumCounters, scenario.DurationMinutes);
        double simulatedWq = _engine.Run(atMinimum, scenario.BaseSeed, notifyObservers: false).AvgWaitInQueue;
        return new StaffingRecommendation(plan.MinimumCounters, plan.TargetMaxWait, plan.Options, simulatedWq);
    }

    public IReadOnlyList<SensitivityPoint> RunSensitivity(ScenarioConfig scenario, IReadOnlyList<double> arrivalRates)
    {
        ArgumentNullException.ThrowIfNull(scenario);
        if (arrivalRates is null || arrivalRates.Count == 0)
        {
            throw new InvalidQueueingParameterException("Cần ít nhất một mức λ để khảo sát");
        }
        return _sensitivity.Analyze(scenario, arrivalRates);
    }
}
