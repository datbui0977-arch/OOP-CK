using BankQueueSimulation.Domain.Counters;
using BankQueueSimulation.Domain.Models;

namespace BankQueueSimulation.Application.Contracts;

/// <summary>
/// FACTORY (TV2 cài đặt): dựng c quầy theo cơ cấu c_j của kịch bản.
/// BR-02: chỉ gắn mã quầy và ngưỡng cảnh báo tải, không làm thay đổi μ.
/// </summary>
public interface ICounterFactory
{
    IReadOnlyList<ServiceCounter> CreateCounters(ScenarioConfig scenario);
}
