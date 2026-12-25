using BankQueueSimulation.Domain.QueueRecords;

namespace BankQueueSimulation.Domain.Models;

/// <summary>
/// Bảng chỉ số thực nghiệm của một phiên [0, T]. Theo BR-04: W̄q tính trên khách đã được gọi vào quầy
/// (kể cả đang phục vụ dở tại T), W̄ chỉ tính trên khách đã rời quầy, khách còn chờ không vào mẫu.
/// </summary>
public sealed class SimulationMetrics
{
    public SimulationMetrics(double durationMinutes, int seed, int arrivedCount,
        IReadOnlyDictionary<string, int> arrivedBySegment, double avgWaitInQueue, double avgQueueLength,
        double avgTimeInSystem, double avgNumberInSystem, double avgUtilization, int maxQueueLength,
        IReadOnlyList<ServiceRecord> records, IReadOnlyList<CounterUtilization> counterStats)
    {
        DurationMinutes = durationMinutes;
        Seed = seed;
        ArrivedCount = arrivedCount;
        ArrivedBySegment = arrivedBySegment;
        AvgWaitInQueue = avgWaitInQueue;
        AvgQueueLength = avgQueueLength;
        AvgTimeInSystem = avgTimeInSystem;
        AvgNumberInSystem = avgNumberInSystem;
        AvgUtilization = avgUtilization;
        MaxQueueLength = maxQueueLength;
        Records = records;
        CounterStats = counterStats;
    }

    /// <summary>T (phút).</summary>
    public double DurationMinutes { get; }

    public int Seed { get; }

    /// <summary>Số khách đến trong [0, T].</summary>
    public int ArrivedCount { get; }

    /// <summary>Số khách đến theo mã phân khúc.</summary>
    public IReadOnlyDictionary<string, int> ArrivedBySegment { get; }

    /// <summary>W̄q (phút).</summary>
    public double AvgWaitInQueue { get; }

    /// <summary>L̄q.</summary>
    public double AvgQueueLength { get; }

    /// <summary>W̄ (phút), chỉ trên khách đã rời quầy.</summary>
    public double AvgTimeInSystem { get; }

    /// <summary>L̄.</summary>
    public double AvgNumberInSystem { get; }

    /// <summary>ρ̄: hệ số sử dụng trung bình của c quầy.</summary>
    public double AvgUtilization { get; }

    public int MaxQueueLength { get; }

    /// <summary>Các lượt đã được gọi vào quầy trong [0, T].</summary>
    public IReadOnlyList<ServiceRecord> Records { get; }

    /// <summary>ρ̄_k của từng quầy.</summary>
    public IReadOnlyList<CounterUtilization> CounterStats { get; }

    public int StartedCount => Records.Count;

    public int CompletedCount => Records.Count(r => r.IsCompleted);
}
