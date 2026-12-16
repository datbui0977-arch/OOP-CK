namespace BankQueueSimulation.Domain.Models;

/// <summary>Một điểm khảo sát độ nhạy theo λ (UC-04): chỉ số giải tích Erlang C tại mức λ đó.</summary>
public sealed class SensitivityPoint
{
    public SensitivityPoint(double arrivalRate, double rho, double wq, double lq)
    {
        ArrivalRate = arrivalRate;
        Rho = rho;
        Wq = wq;
        Lq = lq;
    }

    public double ArrivalRate { get; }

    /// <summary>ρ = λ/(cμ), luôn &lt; 1 (BR-01).</summary>
    public double Rho { get; }

    /// <summary>W_q lý thuyết (phút).</summary>
    public double Wq { get; }

    /// <summary>L_q lý thuyết (khách).</summary>
    public double Lq { get; }
}
