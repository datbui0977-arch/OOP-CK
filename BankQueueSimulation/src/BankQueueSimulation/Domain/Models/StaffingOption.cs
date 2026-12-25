namespace BankQueueSimulation.Domain.Models;

/// <summary>Một phương án số quầy c và thời gian chờ lý thuyết tương ứng.</summary>
public sealed class StaffingOption
{
    public StaffingOption(int counterCount, double rho, double theoreticalWq, bool meetsTarget)
    {
        CounterCount = counterCount;
        Rho = rho;
        TheoreticalWq = theoreticalWq;
        MeetsTarget = meetsTarget;
    }

    public int CounterCount { get; }

    public double Rho { get; }

    public double TheoreticalWq { get; }

    /// <summary>W_q(c) ≤ X.</summary>
    public bool MeetsTarget { get; }
}
