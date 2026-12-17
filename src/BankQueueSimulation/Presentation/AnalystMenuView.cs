using BankQueueSimulation.Application.Coordination;
using BankQueueSimulation.Domain.Models;

namespace BankQueueSimulation.Presentation;

/// <summary>Menu của chuyên viên phân tích: đủ 8 ca sử dụng và sửa tham số thô.</summary>
public sealed class AnalystMenuView : RoleMenuView
{
    public AnalystMenuView(SimulationController controller) : base(controller)
    {
    }

    protected override string Title => "CHUYÊN VIÊN PHÂN TÍCH VẬN HÀNH";

    protected override IReadOnlyList<MenuItem> BuildItems() => new List<MenuItem>
    {
        new("1", "Nạp kịch bản (UC-05)", LoadScenarioAction),
        new("2", "Sửa tham số λ, μ, c, T (UC-05)", OverrideAction),
        new("3", "Chạy một phiên mô phỏng (UC-01)", RunSimulationAction),
        new("4", "Kiểm chứng với Erlang C (UC-02)", ValidationAction),
        new("5", "Tìm số quầy tối thiểu (UC-03)", FindMinimumCountersAction),
        new("6", "Khảo sát độ nhạy theo λ (UC-04)", SensitivityAction),
        new("7", "Xem nhật ký, SLA và cảnh báo (UC-07)", MonitoringAction),
        new("8", "Xuất báo cáo CSV (UC-08)", ExportAction),
    };

    protected override void ShowScenario(ScenarioConfig scenario) => ResultPrinter.PrintScenario(scenario);

    private void OverrideAction()
    {
        if (Controller.CurrentScenario is null)
        {
            throw new InvalidOperationException("Chưa nạp kịch bản để sửa");
        }
        double lambda = ConsoleInput.ReadDouble("  λ (khách/phút): ", 0);
        double mu = ConsoleInput.ReadDouble("  μ (khách/phút/quầy): ", 0);
        int c = ConsoleInput.ReadInt("  c (số quầy): ", 1, 200);
        double t = ConsoleInput.ReadDouble("  T (phút): ", 0);
        ResultPrinter.PrintScenario(Controller.OverrideParameters(lambda, mu, c, t));
    }

    private void ValidationAction()
    {
        Console.WriteLine("  Đang chạy các phiên lặp...");
        ResultPrinter.PrintValidation(Controller.RunValidation());
    }

    private void SensitivityAction()
    {
        double lambdaMin = ConsoleInput.ReadDouble("  λ_min (khách/phút): ", 0);
        double lambdaMax = ConsoleInput.ReadDouble("  λ_max (khách/phút): ", 0);
        double lambdaStep = ConsoleInput.ReadDouble("  Bước Δλ: ", 0);
        ResultPrinter.PrintSensitivity(Controller.RunSensitivity(lambdaMin, lambdaMax, lambdaStep));
    }
}
