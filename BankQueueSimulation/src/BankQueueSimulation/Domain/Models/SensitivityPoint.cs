namespace BankQueueSimulation.Domain.Models;

/// <summary>Một điểm khảo sát độ nhạy theo λ (UC-04). Điểm không ổn định có W_q = NaN.</summary>
public sealed class SensitivityPoint
{
    public SensitivityPoint(double arrivalRate, double rho, bool isStable, double theoreticalWq, double simulatedWq)
    {
        ArrivalRate = arrivalRate;
        Rho = rho;
        IsStable = isStable;
        TheoreticalWq = theoreticalWq;
        SimulatedWq = simulatedWq;
    }

    public double ArrivalRate { get; }

    public double Rho { get; }

    public bool IsStable { get; }

    public double TheoreticalWq { get; }

    public double SimulatedWq { get; }
}
