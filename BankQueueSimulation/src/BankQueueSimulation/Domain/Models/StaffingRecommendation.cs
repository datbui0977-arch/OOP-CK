namespace BankQueueSimulation.Domain.Models;

/// <summary>Kết quả định biên (UC-03): số quầy tối thiểu c_min để W_q ≤ X.</summary>
public sealed class StaffingRecommendation
{
    public StaffingRecommendation(int minimumCounters, double targetMaxWait, IReadOnlyList<StaffingOption> options,
        double? simulatedWqAtMinimum)
    {
        MinimumCounters = minimumCounters;
        TargetMaxWait = targetMaxWait;
        Options = options;
        SimulatedWqAtMinimum = simulatedWqAtMinimum;
    }

    public int MinimumCounters { get; }

    /// <summary>X (phút).</summary>
    public double TargetMaxWait { get; }

    /// <summary>Các phương án từ ⌊λ/μ⌋+1 tới c_min + 2.</summary>
    public IReadOnlyList<StaffingOption> Options { get; }

    /// <summary>W̄q của một phiên mô phỏng với c_min quầy (đối chiếu thêm), nếu có.</summary>
    public double? SimulatedWqAtMinimum { get; }
}
