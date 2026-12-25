using BankQueueSimulation.Domain.Customers;

namespace BankQueueSimulation.Domain.QueueRecords;

/// <summary>
/// Máy bấm số và hàng chờ chung tại sảnh - một hàng cho cả c quầy, đúng cấu trúc M/M/c.
/// BR-02: gọi khách theo thứ tự lấy số (FIFO), không chen hàng, không ai bỏ về.
/// </summary>
public sealed class WaitingQueue
{
    private readonly Queue<QueueTicket> _tickets = new();
    private int _nextTicketNumber = 1;

    /// <summary>Số khách đang ngồi chờ.</summary>
    public int Count => _tickets.Count;

    public bool IsEmpty => _tickets.Count == 0;

    /// <summary>Độ dài hàng chờ lớn nhất trong phiên.</summary>
    public int PeakLength { get; private set; }

    /// <summary>Tổng số phiếu đã cấp.</summary>
    public int IssuedCount { get; private set; }

    /// <summary>Cấp phiếu số cho khách vừa đến.</summary>
    public QueueTicket IssueTicket(Customer customer)
    {
        var ticket = new QueueTicket(_nextTicketNumber, customer);
        _nextTicketNumber++;
        IssuedCount++;
        return ticket;
    }

    /// <summary>Khách ngồi vào hàng vì mọi quầy đều bận.</summary>
    public void Enqueue(QueueTicket ticket)
    {
        ArgumentNullException.ThrowIfNull(ticket);
        if (!ticket.IsWaiting)
        {
            throw new InvalidOperationException($"Phiếu {ticket.TicketNumber} đã được phục vụ, không xếp hàng được");
        }
        _tickets.Enqueue(ticket);
        PeakLength = Math.Max(PeakLength, _tickets.Count);
    }

    /// <summary>BR-02: lấy người lấy số sớm nhất.</summary>
    public QueueTicket DequeueFirst()
    {
        if (_tickets.Count == 0)
        {
            throw new InvalidOperationException("Hàng chờ đang trống");
        }
        return _tickets.Dequeue();
    }
}
