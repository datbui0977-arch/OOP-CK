namespace BankQueueSimulation.Domain.Models;

/// <summary>Kết quả định biên (UC-03): số quầy tối thiểu c_min để W_q ≤ X, tính thuần theo Erlang C.</summary>
public sealed class StaffingRecommendation
{
    public StaffingRecommendation(int minimumCounters, double targetMaxWait, IReadOnlyList<StaffingOption> options)
    {
        MinimumCounters = minimumCounters;
        TargetMaxWait = targetMaxWait;
        Options = options;
    }

    public int MinimumCounters { get; }

    /// <summary>X (phút).</summary>
    public double TargetMaxWait { get; }

    /// <summary>Các phương án từ ⌊λ/μ⌋+1 tới c_min + 2.</summary>
    public IReadOnlyList<StaffingOption> Options { get; }
}
