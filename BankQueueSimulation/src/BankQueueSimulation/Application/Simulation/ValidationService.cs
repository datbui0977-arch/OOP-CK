using BankQueueSimulation.Domain.Exceptions;
using BankQueueSimulation.Domain.Models;

namespace BankQueueSimulation.Application.Simulation;

/// <summary>
/// UC-02: chạy R phiên độc lập (hạt giống baseSeed, baseSeed+1, ...), lấy trung bình,
/// rồi so với Erlang C. Các phiên lặp không báo observer.
/// </summary>
public sealed class ValidationService
{
    // Giá trị t(0.975; df) cho df = 1..30; df lớn hơn dùng 1.96.
    private static readonly double[] TCritical =
    {
        12.706, 4.303, 3.182, 2.776, 2.571, 2.447, 2.365, 2.306, 2.262, 2.228,
        2.201, 2.179, 2.160, 2.145, 2.131, 2.120, 2.110, 2.101, 2.093, 2.086,
        2.080, 2.074, 2.069, 2.064, 2.060, 2.056, 2.052, 2.048, 2.045, 2.042,
    };

    private readonly SimulationEngine _engine;
    private readonly ErlangCCalculator _calculator;

    public ValidationService(SimulationEngine engine, ErlangCCalculator calculator)
    {
        _engine = engine ?? throw new ArgumentNullException(nameof(engine));
        _calculator = calculator ?? throw new ArgumentNullException(nameof(calculator));
    }

    public ValidationReport Validate(ScenarioConfig scenario)
    {
        ArgumentNullException.ThrowIfNull(scenario);
        int r = scenario.Replications;
        if (r < 2)
        {
            throw new InvalidQueueingParameterException("Cần ít nhất 2 phiên lặp để kiểm chứng");
        }
        AnalyticalResult theory = _calculator.Compute(scenario.ArrivalRate, scenario.ServiceRate, scenario.CounterCount);

        var runs = new List<SimulationMetrics>(r);
        for (int i = 0; i < r; i++)
        {
            runs.Add(_engine.Run(scenario, scenario.BaseSeed + i, notifyObservers: false));
        }

        double meanWq = runs.Average(m => m.AvgWaitInQueue);
        double meanLq = runs.Average(m => m.AvgQueueLength);
        double meanW = runs.Average(m => m.AvgTimeInSystem);
        double meanL = runs.Average(m => m.AvgNumberInSystem);
        double meanRho = runs.Average(m => m.AvgUtilization);

        double variance = runs.Sum(m => Math.Pow(m.AvgWaitInQueue - meanWq, 2)) / (r - 1);
        double t = r - 1 <= TCritical.Length ? TCritical[r - 2] : 1.96;
        double halfWidth = t * Math.Sqrt(variance / r);

        var comparisons = new List<MetricComparison>
        {
            new("Wq (phút)", meanWq, theory.Wq),
            new("Lq (khách)", meanLq, theory.Lq),
            new("W (phút)", meanW, theory.W),
            new("L (khách)", meanL, theory.L),
            new("ρ", meanRho, theory.Rho),
        };
        return new ValidationReport(r, meanWq, meanLq, meanW, meanL, meanRho, halfWidth, theory, comparisons);
    }
}
