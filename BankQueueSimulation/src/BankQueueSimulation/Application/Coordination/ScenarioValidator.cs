using BankQueueSimulation.Domain.Exceptions;
using BankQueueSimulation.Domain.Models;

namespace BankQueueSimulation.Application.Coordination;

/// <summary>Kiểm tra tính toàn vẹn của kịch bản trước khi dùng (BR-05). Không đọc file, không tính toán mô phỏng.</summary>
public sealed class ScenarioValidator
{
    private const double Tolerance = 1e-6;

    /// <summary>Ném InvalidScenarioConfigException nếu kịch bản vi phạm.</summary>
    public void Validate(ScenarioConfig scenario)
    {
        ArgumentNullException.ThrowIfNull(scenario);
        if (!(scenario.ArrivalRate > 0) || !(scenario.ServiceRate > 0) || !(scenario.DurationMinutes > 0))
        {
            throw new InvalidScenarioConfigException("λ, μ và T phải > 0");
        }
        if (scenario.CounterCount < 1)
        {
            throw new InvalidScenarioConfigException("Số quầy c phải >= 1");
        }
        if (!(scenario.TargetMaxWaitMinutes > 0))
        {
            throw new InvalidScenarioConfigException("Thời gian chờ mục tiêu X phải > 0");
        }
        if (scenario.Replications < 2)
        {
            throw new InvalidScenarioConfigException("Số phiên lặp R phải >= 2");
        }
        if (scenario.Segments.Count == 0 || scenario.CounterTypes.Count == 0)
        {
            throw new InvalidScenarioConfigException("Kịch bản phải có ít nhất một phân khúc khách và một loại quầy");
        }
        if (scenario.Segments.Select(s => s.Code).Distinct().Count() != scenario.Segments.Count)
        {
            throw new InvalidScenarioConfigException("Mã phân khúc khách bị trùng");
        }

        double totalProportion = scenario.Segments.Sum(s => s.Proportion);
        if (Math.Abs(totalProportion - 1.0) > Tolerance)
        {
            throw new InvalidScenarioConfigException(
                $"Tổng tỷ lệ phân khúc Σp_i = {totalProportion:0.###} (phải bằng 1)");
        }

        int totalCounters = scenario.CounterTypes.Sum(t => t.Count);
        if (totalCounters != scenario.CounterCount)
        {
            throw new InvalidScenarioConfigException(
                $"Tổng số quầy theo loại Σc_j = {totalCounters} khác c = {scenario.CounterCount}");
        }
    }
}
