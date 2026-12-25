using BankQueueSimulation.Domain.Customers;

namespace BankQueueSimulation.Domain.QueueRecords;

/// <summary>
/// Bản ghi một lượt đã được gọi vào quầy (chốt sổ cuối phiên). Bất biến.
/// <see cref="ServiceEndTime"/> rỗng nghĩa là khách đang được phục vụ dở khi phiên kết thúc tại T (BR-04).
/// </summary>
public sealed class ServiceRecord
{
    public ServiceRecord(int ticketNumber, int customerId, CustomerSegment segment, string counterCode,
        double arrivalTime, double serviceStartTime, double? serviceEndTime)
    {
        TicketNumber = ticketNumber;
        CustomerId = customerId;
        Segment = segment ?? throw new ArgumentNullException(nameof(segment));
        CounterCode = counterCode;
        ArrivalTime = arrivalTime;
        ServiceStartTime = serviceStartTime;
        ServiceEndTime = serviceEndTime;
    }

    public int TicketNumber { get; }

    public int CustomerId { get; }

    public CustomerSegment Segment { get; }

    public string CounterCode { get; }

    public double ArrivalTime { get; }

    public double ServiceStartTime { get; }

    public double? ServiceEndTime { get; }

    /// <summary>w_q: thời gian chờ trong hàng.</summary>
    public double WaitTime => ServiceStartTime - ArrivalTime;

    public bool IsCompleted => ServiceEndTime is not null;

    /// <summary>Thời gian lưu hệ thống (chỉ có với khách đã rời quầy).</summary>
    public double? TimeInSystem => ServiceEndTime - ArrivalTime;
}
