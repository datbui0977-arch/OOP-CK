using BankQueueSimulation.Application.Contracts;

namespace BankQueueSimulation.Tests.TestDoubles;

/// <summary>Phân phối giả cho kiểm thử: luôn trả về cùng một giá trị, bỏ qua tốc độ - để tính tay được kết quả.</summary>
public sealed class FixedDistribution : IDistribution
{
    private readonly double _value;

    public FixedDistribution(double value) => _value = value;

    public string Name => $"Cố định {_value}";

    public double Sample(double rate, Random rng) => _value;

    public double GetMean(double rate) => _value;
}
