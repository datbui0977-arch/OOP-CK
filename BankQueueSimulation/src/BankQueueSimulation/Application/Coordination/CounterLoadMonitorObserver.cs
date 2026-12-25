using BankQueueSimulation.Application.Contracts;
using BankQueueSimulation.Domain.Customers;
using BankQueueSimulation.Domain.Events;
using BankQueueSimulation.Domain.Models;

namespace BankQueueSimulation.Application.Coordination;

/// <summary>
/// ConcreteObserver: cuối phiên, hỏi từng loại quầy xem hệ số sử dụng của quầy có vượt ngưỡng không (BR-07).
/// Chỉ cảnh báo, không can thiệp vào mô phỏng.
/// </summary>
public sealed class CounterLoadMonitorObserver : ISimulationObserver, IWarningProvider
{
    private readonly List<CounterLoadWarning> _warnings = new();

    public IReadOnlyList<CounterLoadWarning> Warnings => _warnings;

    public void OnSimulationStarted(ScenarioConfig scenario, int seed) => _warnings.Clear();

    public void OnEventProcessed(DiscreteEvent processedEvent, int queueLength, int busyCounters)
    {
    }

    public void OnServiceStarted(Customer customer, string counterCode, double waitMinutes, double now)
    {
    }

    public void OnSimulationCompleted(SimulationMetrics metrics)
    {
        _warnings.Clear();
        foreach (CounterUtilization stat in metrics.CounterStats)
        {
            if (stat.Type.IsOverloaded(stat.Utilization))
            {
                _warnings.Add(new CounterLoadWarning(stat.CounterCode, stat.Type.DisplayName,
                    stat.Utilization, stat.Type.WarnThreshold));
            }
        }
    }

    public IReadOnlyList<string> GetWarnings() => _warnings.Select(w => $"Quá tải: {w}").ToList();
}
