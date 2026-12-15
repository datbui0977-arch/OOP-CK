using BankQueueSimulation.Domain.Customers;

namespace BankQueueSimulation.Domain.QueueRecords;

/// <summary>
/// Phiếu số của một lượt khách - trạng thái "đang sống": cấp khi khách đến, ghi lúc bắt đầu và lúc kết thúc phục vụ.
/// Cuối phiên được chốt thành <see cref="ServiceRecord"/> chỉ-đọc.
/// </summary>
public sealed class QueueTicket
{
    public QueueTicket(int ticketNumber, Customer customer)
    {
        if (ticketNumber <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(ticketNumber), "Số phiếu phải là số nguyên dương");
        }
        TicketNumber = ticketNumber;
        Customer = customer ?? throw new ArgumentNullException(nameof(customer));
    }

    public int TicketNumber { get; }

    public Customer Customer { get; }

    /// <summary>Thời điểm lấy số = thời điểm khách đến.</summary>
    public double IssuedTime => Customer.ArrivalTime;

    /// <summary>Mã quầy phục vụ; null khi còn đang chờ.</summary>
    public string? CounterCode { get; private set; }

    public double? ServiceStartTime { get; private set; }

    public double? ServiceEndTime { get; private set; }

    public bool IsWaiting => ServiceStartTime is null;

    public bool IsCompleted => ServiceEndTime is not null;

    /// <summary>w_q = t_start - t_arrival (chỉ có khi đã được gọi vào quầy).</summary>
    public double WaitTime => ServiceStartTime is double start
        ? start - IssuedTime
        : throw new InvalidOperationException($"Phiếu {TicketNumber} chưa được phục vụ");

    public void MarkServiceStarted(string counterCode, double startTime)
    {
        if (!IsWaiting)
        {
            throw new InvalidOperationException($"Phiếu {TicketNumber} đã được phục vụ rồi");
        }
        if (startTime < IssuedTime)
        {
            throw new InvalidOperationException($"Phiếu {TicketNumber}: không thể phục vụ trước khi khách đến");
        }
        CounterCode = counterCode;
        ServiceStartTime = startTime;
    }

    public void MarkCompleted(double endTime)
    {
        if (ServiceStartTime is not double start || IsCompleted)
        {
            throw new InvalidOperationException($"Phiếu {TicketNumber}: chỉ kết thúc được lượt đang phục vụ");
        }
        if (endTime < start)
        {
            throw new InvalidOperationException($"Phiếu {TicketNumber}: thời điểm kết thúc sớm hơn lúc bắt đầu");
        }
        ServiceEndTime = endTime;
    }

    /// <summary>Chốt sổ một lượt đã bắt đầu phục vụ (có thể chưa xong nếu bị cắt tại T).</summary>
    public ServiceRecord ToRecord()
    {
        if (ServiceStartTime is not double start)
        {
            throw new InvalidOperationException($"Phiếu {TicketNumber} chưa được phục vụ, không chốt sổ được");
        }
        return new ServiceRecord(TicketNumber, Customer.Id, Customer.Segment, CounterCode ?? string.Empty,
            IssuedTime, start, ServiceEndTime);
    }
}
