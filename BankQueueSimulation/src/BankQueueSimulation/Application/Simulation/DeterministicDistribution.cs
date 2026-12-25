using BankQueueSimulation.Application.Contracts;
using BankQueueSimulation.Domain.Exceptions;

namespace BankQueueSimulation.Application.Simulation;

/// <summary>
/// MỞ RỘNG STRATEGY (TV1): thời gian cố định đúng bằng 1/rate (chữ D trong M/D/c), ví dụ quầy nộp tiền tự động.
/// Thêm lớp này không phải sửa SimulationEngine, chỉ đổi một dòng ở Program.
/// </summary>
public sealed class DeterministicDistribution : IDistribution
{
    public string Name => "Cố định (D)";

    public double Sample(double rate, Random rng) => GetMean(rate);

    public double GetMean(double rate)
    {
        if (!(rate > 0))
        {
            throw new InvalidQueueingParameterException("Tốc độ của phân phối phải > 0");
        }
        return 1.0 / rate;
    }
}
