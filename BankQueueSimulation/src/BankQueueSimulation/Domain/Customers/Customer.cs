namespace BankQueueSimulation.Domain.Customers;

/// <summary>Một khách hàng đến bộ phận CSKH. Bất biến sau khi tạo.</summary>
public sealed class Customer
{
    public Customer(int id, double arrivalTime, CustomerSegment segment)
    {
        if (id <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(id), "Mã khách phải là số nguyên dương");
        }
        if (double.IsNaN(arrivalTime) || arrivalTime < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(arrivalTime), "Thời điểm đến phải >= 0");
        }
        Id = id;
        ArrivalTime = arrivalTime;
        Segment = segment ?? throw new ArgumentNullException(nameof(segment));
    }

    /// <summary>Số thứ tự đến (1, 2, 3...).</summary>
    public int Id { get; }

    /// <summary>Thời điểm đến, tính bằng phút kể từ lúc mở phiên.</summary>
    public double ArrivalTime { get; }

    /// <summary>Phân khúc của khách (quyết định ngưỡng SLA).</summary>
    public CustomerSegment Segment { get; }

    public override string ToString() => $"{Segment.Code} #{Id}";
}
