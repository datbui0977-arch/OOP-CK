namespace BankQueueSimulation.Domain.Models;

/// <summary>Chỉ số lý thuyết ở trạng thái dừng của M/M/c theo công thức Erlang C.</summary>
public sealed class AnalyticalResult
{
    public AnalyticalResult(int counterCount, double rho, double emptyProbability, double waitProbability,
        double lq, double wq, double w, double l)
    {
        CounterCount = counterCount;
        Rho = rho;
        EmptyProbability = emptyProbability;
        WaitProbability = waitProbability;
        Lq = lq;
        Wq = wq;
        W = w;
        L = l;
    }

    public int CounterCount { get; }

    /// <summary>ρ = λ/(cμ).</summary>
    public double Rho { get; }

    /// <summary>P0: xác suất không có khách nào trong phòng.</summary>
    public double EmptyProbability { get; }

    /// <summary>C(c, a): xác suất khách đến phải chờ.</summary>
    public double WaitProbability { get; }

    /// <summary>Số khách chờ trung bình.</summary>
    public double Lq { get; }

    /// <summary>Thời gian chờ trung bình trong hàng (phút).</summary>
    public double Wq { get; }

    /// <summary>Thời gian lưu hệ thống trung bình (phút).</summary>
    public double W { get; }

    /// <summary>Số khách trung bình trong hệ thống.</summary>
    public double L { get; }
}
