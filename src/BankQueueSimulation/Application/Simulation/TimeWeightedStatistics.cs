namespace BankQueueSimulation.Application.Simulation;

/// <summary>
/// Tích phân bậc thang theo thời gian: cộng dồn "số khách × khoảng thời gian giữ nguyên số khách đó"
/// trên đoạn [0, T], rồi chia cho T để ra L̄q và L̄.
/// </summary>
public sealed class TimeWeightedStatistics
{
    private readonly double _horizon;
    private double _lastTime;
    private double _queueArea;
    private double _systemArea;

    public TimeWeightedStatistics(double horizon)
    {
        if (!(horizon > 0))
        {
            throw new ArgumentOutOfRangeException(nameof(horizon), "Thời lượng phiên phải > 0");
        }
        _horizon = horizon;
    }

    /// <summary>
    /// Ghi nhận: từ lần cập nhật trước tới <paramref name="time"/> có <paramref name="queueLength"/> khách chờ
    /// và <paramref name="busyCounters"/> quầy bận. Gọi TRƯỚC khi trạng thái thay đổi tại thời điểm mới.
    /// Phần vượt quá T không được cộng (BR-04).
    /// </summary>
    public void Accumulate(double time, int queueLength, int busyCounters)
    {
        if (time < _lastTime)
        {
            throw new InvalidOperationException("Không thể tích lũy ngược thời gian");
        }
        double duration = Math.Min(time, _horizon) - Math.Min(_lastTime, _horizon);
        _queueArea += queueLength * duration;
        _systemArea += (queueLength + busyCounters) * duration;
        _lastTime = time;
    }

    /// <summary>L̄q trên [0, T].</summary>
    public double AverageQueueLength => _queueArea / _horizon;

    /// <summary>L̄ trên [0, T].</summary>
    public double AverageNumberInSystem => _systemArea / _horizon;
}
