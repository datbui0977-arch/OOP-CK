namespace BankQueueSimulation.Domain.Models;

/// <summary>Tóm tắt giám sát của phiên gần nhất (UC-07): nhật ký, SLA theo phân khúc, cảnh báo.</summary>
public sealed class MonitoringSummary
{
    public MonitoringSummary(int eventCount, IReadOnlyList<EventLogEntry> recentEvents,
        IReadOnlyList<SegmentSlaStatistics> slaStatistics, IReadOnlyList<string> warnings)
    {
        EventCount = eventCount;
        RecentEvents = recentEvents;
        SlaStatistics = slaStatistics;
        Warnings = warnings;
    }

    /// <summary>Tổng số sự kiện đã ghi.</summary>
    public int EventCount { get; }

    /// <summary>Các sự kiện cuối cùng (để in nhanh).</summary>
    public IReadOnlyList<EventLogEntry> RecentEvents { get; }

    public IReadOnlyList<SegmentSlaStatistics> SlaStatistics { get; }

    public IReadOnlyList<string> Warnings { get; }
}
