namespace BankQueueSimulation.Domain.Models;

/// <summary>Một dòng nhật ký sự kiện của phiên mô phỏng.</summary>
public sealed class EventLogEntry
{
    public EventLogEntry(double time, string kind, string description, int queueLength, int busyCounters)
    {
        Time = time;
        Kind = kind;
        Description = description;
        QueueLength = queueLength;
        BusyCounters = busyCounters;
    }

    public double Time { get; }

    public string Kind { get; }

    public string Description { get; }

    /// <summary>Số khách đang chờ sau sự kiện.</summary>
    public int QueueLength { get; }

    /// <summary>Số quầy bận sau sự kiện.</summary>
    public int BusyCounters { get; }

    public override string ToString() =>
        $"[{Time,8:F2}] {Kind,-8} {Description} | chờ={QueueLength}, quầy bận={BusyCounters}";
}
