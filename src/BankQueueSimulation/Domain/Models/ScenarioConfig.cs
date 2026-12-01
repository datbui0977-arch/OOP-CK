using BankQueueSimulation.Domain.Counters;
using BankQueueSimulation.Domain.Customers;

namespace BankQueueSimulation.Domain.Models;

/// <summary>
/// Kịch bản vận hành (giờ thường, giờ cao điểm...): tham số M/M/c, cơ cấu phân khúc khách, cơ cấu quầy
/// và cài đặt thí nghiệm. Bất biến; kiểm tra toàn vẹn (BR-05) do ScenarioValidator làm.
/// </summary>
public sealed class ScenarioConfig
{
    public ScenarioConfig(string name, double arrivalRate, double serviceRate, int counterCount,
        double durationMinutes, IReadOnlyList<CustomerSegment> segments, IReadOnlyList<CounterType> counterTypes,
        double targetMaxWaitMinutes, int replications, int baseSeed)
    {
        Name = string.IsNullOrWhiteSpace(name) ? "Kịch bản" : name;
        ArrivalRate = arrivalRate;
        ServiceRate = serviceRate;
        CounterCount = counterCount;
        DurationMinutes = durationMinutes;
        Segments = (segments ?? throw new ArgumentNullException(nameof(segments))).ToList();
        CounterTypes = (counterTypes ?? throw new ArgumentNullException(nameof(counterTypes))).ToList();
        TargetMaxWaitMinutes = targetMaxWaitMinutes;
        Replications = replications;
        BaseSeed = baseSeed;
    }

    public string Name { get; }

    /// <summary>λ: khách đến trung bình mỗi phút.</summary>
    public double ArrivalRate { get; }

    /// <summary>μ: khách một quầy phục vụ được trung bình mỗi phút (thời gian phục vụ TB = 1/μ).</summary>
    public double ServiceRate { get; }

    /// <summary>c: tổng số quầy.</summary>
    public int CounterCount { get; }

    /// <summary>T: thời lượng phiên mô phỏng (phút).</summary>
    public double DurationMinutes { get; }

    public IReadOnlyList<CustomerSegment> Segments { get; }

    public IReadOnlyList<CounterType> CounterTypes { get; }

    /// <summary>X: thời gian chờ trung bình mục tiêu dùng cho định biên (phút).</summary>
    public double TargetMaxWaitMinutes { get; }

    /// <summary>R: số phiên lặp khi kiểm chứng.</summary>
    public int Replications { get; }

    /// <summary>Hạt giống ngẫu nhiên gốc: cùng hạt giống thì cùng kết quả.</summary>
    public int BaseSeed { get; }

    /// <summary>ρ = λ / (c·μ).</summary>
    public double TrafficIntensity => ArrivalRate / (CounterCount * ServiceRate);

    /// <summary>
    /// Bản sao với λ, μ, c, T mới (chuyên viên sửa tham số thô). Khi c tăng, loại quầy đầu tiên được thêm quầy;
    /// khi c giảm, bớt lần lượt từ loại đầu tiên. Nhờ vậy vẫn giữ Σc_j = c.
    /// </summary>
    public ScenarioConfig WithParameters(double arrivalRate, double serviceRate, int counterCount, double durationMinutes)
    {
        var types = CounterTypes.ToList();
        int diff = counterCount - CounterCount;
        if (types.Count > 0 && diff > 0)
        {
            types[0] = types[0].WithCount(types[0].Count + diff);
        }
        // Giảm quầy: bớt lần lượt từ loại đầu tiên, không loại nào xuống dưới 0.
        for (int i = 0; i < types.Count && diff < 0; i++)
        {
            int removed = Math.Min(types[i].Count, -diff);
            types[i] = types[i].WithCount(types[i].Count - removed);
            diff += removed;
        }
        return new ScenarioConfig(Name, arrivalRate, serviceRate, counterCount, durationMinutes,
            Segments, types, TargetMaxWaitMinutes, Replications, BaseSeed);
    }

    public override string ToString() => Name;
}
