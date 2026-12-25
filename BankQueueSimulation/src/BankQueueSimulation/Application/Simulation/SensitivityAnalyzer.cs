using BankQueueSimulation.Domain.Models;

namespace BankQueueSimulation.Application.Simulation;

/// <summary>
/// UC-04: giữ μ, c, T; thay λ theo danh sách, mỗi mức tính W_q lý thuyết và chạy một phiên mô phỏng.
/// Mức λ làm ρ ≥ 1 được đánh dấu không ổn định (W_q = NaN), không chạy mô phỏng (BR-01).
/// </summary>
public sealed class SensitivityAnalyzer
{
    private readonly SimulationEngine _engine;
    private readonly ErlangCCalculator _calculator;

    public SensitivityAnalyzer(SimulationEngine engine, ErlangCCalculator calculator)
    {
        _engine = engine ?? throw new ArgumentNullException(nameof(engine));
        _calculator = calculator ?? throw new ArgumentNullException(nameof(calculator));
    }

    public IReadOnlyList<SensitivityPoint> Analyze(ScenarioConfig scenario, IReadOnlyList<double> arrivalRates)
    {
        ArgumentNullException.ThrowIfNull(scenario);
        ArgumentNullException.ThrowIfNull(arrivalRates);
        var points = new List<SensitivityPoint>(arrivalRates.Count);
        foreach (double lambda in arrivalRates)
        {
            double rho = _calculator.TrafficIntensity(lambda, scenario.ServiceRate, scenario.CounterCount);
            if (!(lambda > 0) || rho >= 1.0)
            {
                points.Add(new SensitivityPoint(lambda, rho, false, double.NaN, double.NaN));
                continue;
            }
            double theory = _calculator.Compute(lambda, scenario.ServiceRate, scenario.CounterCount).Wq;
            ScenarioConfig variant = scenario.WithParameters(lambda, scenario.ServiceRate, scenario.CounterCount,
                scenario.DurationMinutes);
            double simulated = _engine.Run(variant, scenario.BaseSeed, notifyObservers: false).AvgWaitInQueue;
            points.Add(new SensitivityPoint(lambda, rho, true, theory, simulated));
        }
        return points;
    }
}
