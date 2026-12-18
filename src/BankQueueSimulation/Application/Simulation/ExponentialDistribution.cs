using BankQueueSimulation.Application.Contracts;
using BankQueueSimulation.Domain.Exceptions;

namespace BankQueueSimulation.Application.Simulation;

/// <summary>
/// Phân phối mũ (chữ M trong M/M/c). Phương pháp biến đổi ngược:
/// U ~ Uniform(0,1) thì X = -ln(1 - U) / rate ~ Exp(rate), trung bình 1/rate.
/// </summary>
public sealed class ExponentialDistribution : IDistribution
{
    public string Name => "Mũ (M)";

    public double Sample(double rate, Random rng)
    {
        ArgumentNullException.ThrowIfNull(rng);
        EnsurePositive(rate);
        return -Math.Log(1.0 - rng.NextDouble()) / rate;
    }

    public double GetMean(double rate)
    {
        EnsurePositive(rate);
        return 1.0 / rate;
    }

    private static void EnsurePositive(double rate)
    {
        if (!(rate > 0))
        {
            throw new InvalidQueueingParameterException("Tốc độ của phân phối phải > 0");
        }
    }
}
