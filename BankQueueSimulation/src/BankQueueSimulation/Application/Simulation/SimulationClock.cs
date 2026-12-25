namespace BankQueueSimulation.Application.Simulation;

/// <summary>
/// Đồng hồ mô phỏng. Không trôi đều mà nhảy thẳng tới thời điểm của sự kiện kế tiếp
/// (ý nghĩa của "mô phỏng sự kiện rời rạc"). Không bao giờ chạy lùi.
/// </summary>
public sealed class SimulationClock
{
    public double Now { get; private set; }

    public void AdvanceTo(double time)
    {
        if (double.IsNaN(time) || time < Now)
        {
            throw new InvalidOperationException($"Đồng hồ không thể lùi từ {Now:F4} về {time:F4}");
        }
        Now = time;
    }
}
