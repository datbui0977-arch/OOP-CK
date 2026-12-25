using BankQueueSimulation.Application.Contracts;
using BankQueueSimulation.Domain.Customers;
using BankQueueSimulation.Domain.Events;
using BankQueueSimulation.Domain.Models;

namespace BankQueueSimulation.Application.Coordination;

/// <summary>
/// MỞ RỘNG OBSERVER (TV2): cảnh báo khi hàng chờ ở sảnh vượt <c>threshold</c> người (ví dụ để mở thêm ghế chờ
/// hoặc điều động nhân viên). Thêm lớp này không phải sửa bộ máy mô phỏng hay bộ điều khiển.
/// </summary>
public sealed class QueueLengthAlertObserver : ISimulationObserver, IWarningProvider
{
    private readonly int _threshold;
    private bool _aboveThreshold;

    public QueueLengthAlertObserver(int threshold)
    {
        if (threshold < 1)
        {
            throw new ArgumentOutOfRangeException(nameof(threshold), "Ngưỡng phải >= 1");
        }
        _threshold = threshold;
    }

    /// <summary>Số lần hàng chờ vượt ngưỡng (tính mỗi lần đi từ dưới lên trên ngưỡng).</summary>
    public int AlertCount { get; private set; }

    public double? FirstAlertTime { get; private set; }

    public int PeakQueueLength { get; private set; }

    public void OnSimulationStarted(ScenarioConfig scenario, int seed)
    {
        _aboveThreshold = false;
        AlertCount = 0;
        FirstAlertTime = null;
        PeakQueueLength = 0;
    }

    public void OnEventProcessed(DiscreteEvent processedEvent, int queueLength, int busyCounters)
    {
        PeakQueueLength = Math.Max(PeakQueueLength, queueLength);
        if (queueLength > _threshold && !_aboveThreshold)
        {
            _aboveThreshold = true;
            AlertCount++;
            FirstAlertTime ??= processedEvent.Time;
        }
        else if (queueLength <= _threshold)
        {
            _aboveThreshold = false;
        }
    }

    public void OnServiceStarted(Customer customer, string counterCode, double waitMinutes, double now)
    {
    }

    public void OnSimulationCompleted(SimulationMetrics metrics)
    {
    }

    public IReadOnlyList<string> GetWarnings() => AlertCount == 0
        ? Array.Empty<string>()
        : new[]
        {
            $"Hàng chờ vượt {_threshold} người {AlertCount} lần (lần đầu ở phút {FirstAlertTime:0.0}, đông nhất {PeakQueueLength} người)",
        };
}
