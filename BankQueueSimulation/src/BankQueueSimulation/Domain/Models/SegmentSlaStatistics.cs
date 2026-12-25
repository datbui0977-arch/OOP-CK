namespace BankQueueSimulation.Domain.Models;

/// <summary>Thống kê SLA của một phân khúc trong phiên (BR-06).</summary>
public sealed class SegmentSlaStatistics
{
    public SegmentSlaStatistics(string segmentCode, string displayName, double slaMaxWaitMinutes,
        int servedCount, int violatedCount, double averageWait, double maxWait)
    {
        SegmentCode = segmentCode;
        DisplayName = displayName;
        SlaMaxWaitMinutes = slaMaxWaitMinutes;
        ServedCount = servedCount;
        ViolatedCount = violatedCount;
        AverageWait = averageWait;
        MaxWait = maxWait;
    }

    public string SegmentCode { get; }

    public string DisplayName { get; }

    public double SlaMaxWaitMinutes { get; }

    /// <summary>Số khách đã được gọi vào quầy.</summary>
    public int ServedCount { get; }

    /// <summary>Số khách chờ quá ngưỡng.</summary>
    public int ViolatedCount { get; }

    public double AverageWait { get; }

    public double MaxWait { get; }

    /// <summary>Tỷ lệ vi phạm = vi phạm / đã phục vụ.</summary>
    public double ViolationRate => ServedCount == 0 ? 0 : (double)ViolatedCount / ServedCount;
}
