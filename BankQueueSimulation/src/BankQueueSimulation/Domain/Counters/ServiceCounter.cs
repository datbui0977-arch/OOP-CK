using BankQueueSimulation.Domain.QueueRecords;

namespace BankQueueSimulation.Domain.Counters;

/// <summary>
/// Một quầy phục vụ. Tự giữ phiếu đang phục vụ và tự đo thời gian bận để tính hệ số sử dụng ρ_k.
/// Mỗi quầy chỉ phục vụ tối đa 1 khách tại một thời điểm.
/// </summary>
public sealed class ServiceCounter
{
    private QueueTicket? _currentTicket;
    private double _busySince;
    private double _busyTime;

    public ServiceCounter(int number, string code, CounterType type)
    {
        if (number <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(number), "Số thứ tự quầy phải là số nguyên dương");
        }
        Number = number;
        Code = string.IsNullOrWhiteSpace(code) ? $"Q-{number:D2}" : code;
        Type = type ?? throw new ArgumentNullException(nameof(type));
    }

    /// <summary>Số thứ tự 1..c; quầy số nhỏ được giao khách trước.</summary>
    public int Number { get; }

    /// <summary>Mã hiển thị, ví dụ GDV-01.</summary>
    public string Code { get; }

    public CounterType Type { get; }

    public bool IsBusy => _currentTicket is not null;

    /// <summary>Phiếu đang phục vụ (null nếu quầy trống).</summary>
    public QueueTicket? CurrentTicket => _currentTicket;

    /// <summary>Tổng thời gian bận đã cộng dồn (phút).</summary>
    public double BusyTime => _busyTime;

    /// <summary>Nhận một khách. Quầy đang bận thì từ chối (mỗi quầy tối đa 1 khách).</summary>
    public void StartService(QueueTicket ticket, double now)
    {
        ArgumentNullException.ThrowIfNull(ticket);
        if (_currentTicket is not null)
        {
            throw new InvalidOperationException($"Quầy {Code} đang bận, không nhận thêm khách");
        }
        ticket.MarkServiceStarted(Code, now);
        _currentTicket = ticket;
        _busySince = now;
    }

    /// <summary>Phục vụ xong khách hiện tại; trả lại phiếu, quầy chuyển sang trống.</summary>
    public QueueTicket CompleteService(double now)
    {
        QueueTicket ticket = _currentTicket
            ?? throw new InvalidOperationException($"Quầy {Code} đang trống, không có khách để kết thúc");
        ticket.MarkCompleted(now);
        _busyTime += now - _busySince;
        _currentTicket = null;
        return ticket;
    }

    /// <summary>
    /// Chốt thời gian bận tại mốc cuối phiên T: nếu đang phục vụ dở thì cộng phần bận tới T,
    /// khách vẫn ở quầy (BR-04).
    /// </summary>
    public void CloseAt(double endTime)
    {
        if (_currentTicket is not null && endTime > _busySince)
        {
            _busyTime += endTime - _busySince;
            _busySince = endTime;
        }
    }

    /// <summary>ρ_k = thời gian bận / thời lượng phiên.</summary>
    public double GetUtilization(double duration) => duration <= 0 ? 0 : _busyTime / duration;

    public override string ToString() => $"{Code} ({Type.DisplayName})";
}
