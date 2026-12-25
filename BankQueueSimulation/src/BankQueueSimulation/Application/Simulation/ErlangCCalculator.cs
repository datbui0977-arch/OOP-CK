using BankQueueSimulation.Domain.Exceptions;
using BankQueueSimulation.Domain.Models;

namespace BankQueueSimulation.Application.Simulation;

/// <summary>
/// Công thức giải tích Erlang C cho M/M/c. Tính Erlang B bằng truy hồi
/// B(k) = a·B(k-1) / (k + a·B(k-1)) để không tràn số khi c lớn.
/// </summary>
public sealed class ErlangCCalculator
{
    /// <summary>ρ = λ/(cμ).</summary>
    public double TrafficIntensity(double arrivalRate, double serviceRate, int counterCount) =>
        arrivalRate / (counterCount * serviceRate);

    /// <summary>BR-01: tham số phải dương và hệ thống phải ổn định (ρ &lt; 1).</summary>
    public void EnsureStable(double arrivalRate, double serviceRate, int counterCount)
    {
        if (!(arrivalRate > 0) || !(serviceRate > 0))
        {
            throw new InvalidQueueingParameterException("λ và μ phải > 0");
        }
        if (counterCount < 1)
        {
            throw new InvalidQueueingParameterException("Số quầy c phải >= 1");
        }
        double rho = TrafficIntensity(arrivalRate, serviceRate, counterCount);
        if (rho >= 1.0)
        {
            throw new InvalidQueueingParameterException(
                $"Hệ thống không ổn định: ρ = {rho:0.0000} >= 1 (hàng chờ dài vô hạn)");
        }
    }

    public AnalyticalResult Compute(double arrivalRate, double serviceRate, int counterCount)
    {
        EnsureStable(arrivalRate, serviceRate, counterCount);
        int c = counterCount;
        double a = arrivalRate / serviceRate;
        double rho = a / c;

        double erlangB = 1.0;
        for (int k = 1; k <= c; k++)
        {
            erlangB = a * erlangB / (k + a * erlangB);
        }
        double waitProbability = erlangB / (1.0 - rho * (1.0 - erlangB));

        // P0 = 1 / ( Σ_{k=0}^{c-1} a^k/k! + a^c/(c!(1-ρ)) )
        double term = 1.0;
        double sum = 0.0;
        for (int k = 0; k < c; k++)
        {
            sum += term;
            term *= a / (k + 1);
        }
        double p0 = 1.0 / (sum + term / (1.0 - rho));

        double lq = waitProbability * rho / (1.0 - rho);
        double wq = lq / arrivalRate;               // định luật Little
        double w = wq + 1.0 / serviceRate;
        double l = arrivalRate * w;
        return new AnalyticalResult(c, rho, p0, waitProbability, lq, wq, w, l);
    }
}
