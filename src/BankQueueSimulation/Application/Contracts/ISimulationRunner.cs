using BankQueueSimulation.Domain.Models;

namespace BankQueueSimulation.Application.Contracts;

/// <summary>
/// Hợp đồng ghép hai phân hệ: TV1 cài đặt (SimulationRunner), TV2 gọi từ SimulationController.
/// TV2 chỉ biết interface này, không biết bộ máy bên trong.
/// </summary>
public interface ISimulationRunner
{
    /// <summary>UC-01: một phiên với hạt giống gốc của kịch bản; observer được báo tin.</summary>
    SimulationMetrics RunSingle(ScenarioConfig scenario);

    /// <summary>UC-02: R phiên lặp so với Erlang C.</summary>
    ValidationReport RunValidation(ScenarioConfig scenario);

    /// <summary>UC-03: c_min để W_q ≤ X (giải tích Erlang C).</summary>
    StaffingRecommendation FindMinimumCounters(ScenarioConfig scenario);

    /// <summary>UC-04: quét λ trên [λ_min, λ_max] bước Δλ (giải tích Erlang C); từ chối cả dải nếu có ρ ≥ 1.</summary>
    IReadOnlyList<SensitivityPoint> RunSensitivity(ScenarioConfig scenario, double lambdaMin, double lambdaMax,
        double lambdaStep);
}
