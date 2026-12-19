using BankQueueSimulation.Domain.Exceptions;
using BankQueueSimulation.Domain.Models;

namespace BankQueueSimulation.Application.Simulation;

/// <summary>
/// UC-04: giữ c, μ; quét λ trên dải [λ_min, λ_max] với bước Δλ, tính ρ, W_q, L_q theo Erlang C.
/// BR-01: nếu có bất kỳ điểm nào ρ ≥ 1 thì từ chối cả dải, không tính điểm nào.
/// </summary>
public sealed class SensitivityAnalyzer
{
    private const int MaxPoints = 1000;
    private readonly ErlangCCalculator _calculator;

    public SensitivityAnalyzer(ErlangCCalculator calculator)
    {
        _calculator = calculator ?? throw new ArgumentNullException(nameof(calculator));
    }

    public IReadOnlyList<SensitivityPoint> Analyze(ScenarioConfig scenario, double lambdaMin, double lambdaMax,
        double lambdaStep)
    {
        ArgumentNullException.ThrowIfNull(scenario);
        IReadOnlyList<double> lambdas = BuildRange(lambdaMin, lambdaMax, lambdaStep);

        // BR-01: kiểm tra toàn dải trước khi tính.
        foreach (double lambda in lambdas)
        {
            double rho = _calculator.TrafficIntensity(lambda, scenario.ServiceRate, scenario.CounterCount);
            if (rho >= 1.0)
            {
                double limit = scenario.CounterCount * scenario.ServiceRate;
                throw new InvalidQueueingParameterException(
                    $"Dải λ vi phạm BR-01: tại λ = {lambda:0.###}, ρ = {rho:0.0000} >= 1. " +
                    $"Với c = {scenario.CounterCount}, μ = {scenario.ServiceRate:0.###} cần λ_max < {limit:0.###}");
            }
        }

        var points = new List<SensitivityPoint>(lambdas.Count);
        foreach (double lambda in lambdas)
        {
            AnalyticalResult r = _calculator.Compute(lambda, scenario.ServiceRate, scenario.CounterCount);
            points.Add(new SensitivityPoint(lambda, r.Rho, r.Wq, r.Lq));
        }
        return points;
    }

    private static IReadOnlyList<double> BuildRange(double lambdaMin, double lambdaMax, double lambdaStep)
    {
        if (!(lambdaMin > 0) || !(lambdaStep > 0) || !(lambdaMax >= lambdaMin))
        {
            throw new InvalidQueueingParameterException("Dải λ không hợp lệ: cần 0 < λ_min ≤ λ_max và Δλ > 0");
        }
        int count = (int)Math.Floor((lambdaMax - lambdaMin) / lambdaStep + 1e-9) + 1;
        if (count > MaxPoints)
        {
            throw new InvalidQueueingParameterException($"Dải λ có quá nhiều điểm (tối đa {MaxPoints})");
        }
        var lambdas = new List<double>(count);
        for (int k = 0; k < count; k++)
        {
            lambdas.Add(Math.Round(lambdaMin + k * lambdaStep, 10));
        }
        return lambdas;
    }
}
