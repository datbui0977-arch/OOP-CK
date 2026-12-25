namespace BankQueueSimulation.Domain.Events;

/// <summary>
/// Biến cố rời rạc: một việc xảy ra tại một thời điểm và làm đổi trạng thái hệ thống.
/// So sánh được với nhau để xếp vào danh sách sự kiện tương lai.
/// </summary>
public abstract class DiscreteEvent : IComparable<DiscreteEvent>
{
    protected DiscreteEvent(int eventId, double time)
    {
        if (double.IsNaN(time) || time < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(time), "Thời điểm sự kiện phải >= 0");
        }
        EventId = eventId;
        Time = time;
    }

    /// <summary>Số thứ tự tạo sự kiện - phân xử khi trùng cả thời điểm lẫn độ ưu tiên.</summary>
    public int EventId { get; }

    /// <summary>Thời điểm xảy ra (phút).</summary>
    public double Time { get; }

    /// <summary>Tên loại sự kiện để ghi nhật ký.</summary>
    public abstract string Kind { get; }

    /// <summary>Cùng thời điểm thì số nhỏ xử lý trước: rời quầy (0) trước khách đến (1), hết giờ (2) sau cùng.</summary>
    protected abstract int Priority { get; }

    /// <summary>Mô tả ngắn cho nhật ký.</summary>
    public abstract string Describe();

    /// <summary>Gọi phương thức xử lý tương ứng của bộ máy (đa hình thay cho switch).</summary>
    public abstract void Dispatch(IEventHandler handler);

    public int CompareTo(DiscreteEvent? other)
    {
        if (other is null)
        {
            return 1;
        }
        int byTime = Time.CompareTo(other.Time);
        if (byTime != 0)
        {
            return byTime;
        }
        int byPriority = Priority.CompareTo(other.Priority);
        return byPriority != 0 ? byPriority : EventId.CompareTo(other.EventId);
    }

    public override string ToString() => $"[{Time:F2}] {Kind}: {Describe()}";
}
