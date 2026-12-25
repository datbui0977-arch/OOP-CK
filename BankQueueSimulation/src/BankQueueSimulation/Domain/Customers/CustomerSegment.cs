using BankQueueSimulation.Domain.Exceptions;

namespace BankQueueSimulation.Domain.Customers;

/// <summary>
/// Phân khúc khách hàng (Phổ thông, VIP, SME...). Là dữ liệu đọc từ kịch bản, không phải lớp con của Customer:
/// các phân khúc chỉ khác nhau ở tỷ lệ xuất hiện và ngưỡng chờ cam kết, không khác hành vi hay tốc độ phục vụ (BR-02).
/// </summary>
public sealed class CustomerSegment
{
    public CustomerSegment(string code, string displayName, double proportion, double slaMaxWaitMinutes)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new InvalidScenarioConfigException("Mã phân khúc không được rỗng");
        }
        if (!(proportion >= 0 && proportion <= 1))
        {
            throw new InvalidScenarioConfigException($"Tỷ lệ của phân khúc {code} phải nằm trong [0, 1]");
        }
        if (!(slaMaxWaitMinutes > 0))
        {
            throw new InvalidScenarioConfigException($"Ngưỡng SLA của phân khúc {code} phải > 0 phút");
        }
        Code = code;
        DisplayName = string.IsNullOrWhiteSpace(displayName) ? code : displayName;
        Proportion = proportion;
        SlaMaxWaitMinutes = slaMaxWaitMinutes;
    }

    /// <summary>Mã phân khúc, ví dụ VIP.</summary>
    public string Code { get; }

    /// <summary>Tên hiển thị.</summary>
    public string DisplayName { get; }

    /// <summary>p_i: xác suất một khách đến thuộc phân khúc này.</summary>
    public double Proportion { get; }

    /// <summary>SLA_max,i: thời gian chờ tối đa đã cam kết (phút).</summary>
    public double SlaMaxWaitMinutes { get; }

    /// <summary>
    /// BR-06: vi phạm SLA khi và chỉ khi thời gian chờ trong hàng (từ lúc lấy số tới lúc được gọi vào quầy)
    /// lớn hơn ngưỡng của phân khúc. Thời gian giao dịch không tính.
    /// </summary>
    public bool IsSlaViolated(double waitMinutes) => waitMinutes > SlaMaxWaitMinutes;

    public override string ToString() => DisplayName;
}
