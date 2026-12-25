using BankQueueSimulation.Domain.Exceptions;

namespace BankQueueSimulation.Domain.Counters;

/// <summary>
/// Loại quầy (giao dịch viên, quầy hỗ trợ...). Là dữ liệu đọc từ kịch bản: mọi loại quầy phục vụ cùng tốc độ μ (BR-02),
/// chỉ khác số lượng c_j và ngưỡng cảnh báo tải ρ_warn,j.
/// </summary>
public sealed class CounterType
{
    public CounterType(string code, string displayName, int count, double warnThreshold, string? codePrefix = null)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            throw new InvalidScenarioConfigException("Mã loại quầy không được rỗng");
        }
        if (count < 0)
        {
            throw new InvalidScenarioConfigException($"Số quầy loại {code} không được âm");
        }
        if (!(warnThreshold > 0 && warnThreshold < 1))
        {
            throw new InvalidScenarioConfigException($"Ngưỡng cảnh báo tải của loại {code} phải nằm trong (0, 1)");
        }
        Code = code;
        DisplayName = string.IsNullOrWhiteSpace(displayName) ? code : displayName;
        Count = count;
        WarnThreshold = warnThreshold;
        CodePrefix = string.IsNullOrWhiteSpace(codePrefix) ? code : codePrefix;
    }

    public string Code { get; }

    public string DisplayName { get; }

    /// <summary>c_j: số quầy thuộc loại này.</summary>
    public int Count { get; }

    /// <summary>ρ_warn,j: hệ số sử dụng vượt ngưỡng này thì cảnh báo quá tải.</summary>
    public double WarnThreshold { get; }

    /// <summary>Tiền tố mã quầy hiển thị, ví dụ GDV → GDV-01.</summary>
    public string CodePrefix { get; }

    /// <summary>BR-07: quầy quá tải khi hệ số sử dụng thực tế vượt ngưỡng của loại quầy. Chỉ cảnh báo, không đổi μ.</summary>
    public bool IsOverloaded(double utilization) => utilization > WarnThreshold;

    /// <summary>Bản sao với số lượng quầy khác (dùng khi chuyên viên sửa tổng số quầy c).</summary>
    public CounterType WithCount(int count) => new(Code, DisplayName, count, WarnThreshold, CodePrefix);

    public override string ToString() => DisplayName;
}
