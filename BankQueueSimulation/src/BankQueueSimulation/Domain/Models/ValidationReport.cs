namespace BankQueueSimulation.Domain.Models;

/// <summary>Kết quả kiểm chứng R phiên mô phỏng với công thức Erlang C (UC-02).</summary>
public sealed class ValidationReport
{
    public ValidationReport(int replications, double meanWq, double meanLq, double meanW, double meanL,
        double meanRho, double wqHalfWidth95, AnalyticalResult theory, IReadOnlyList<MetricComparison> comparisons)
    {
        Replications = replications;
        MeanWq = meanWq;
        MeanLq = meanLq;
        MeanW = meanW;
        MeanL = meanL;
        MeanRho = meanRho;
        WqHalfWidth95 = wqHalfWidth95;
        Theory = theory;
        Comparisons = comparisons;
    }

    public int Replications { get; }

    public double MeanWq { get; }

    public double MeanLq { get; }

    public double MeanW { get; }

    public double MeanL { get; }

    public double MeanRho { get; }

    /// <summary>Nửa độ rộng khoảng tin cậy 95% của W̄q (phân phối t, R - 1 bậc tự do).</summary>
    public double WqHalfWidth95 { get; }

    public AnalyticalResult Theory { get; }

    public IReadOnlyList<MetricComparison> Comparisons { get; }

    /// <summary>W_q lý thuyết có nằm trong khoảng tin cậy 95% của mô phỏng không.</summary>
    public bool TheoryInsideConfidenceInterval => Math.Abs(MeanWq - Theory.Wq) <= WqHalfWidth95;
}
