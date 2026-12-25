using BankQueueSimulation.Application.Coordination;
using BankQueueSimulation.Domain.Models;

namespace BankQueueSimulation.Presentation;

/// <summary>
/// Menu của quản lý phòng giao dịch (BR-08): chỉ kịch bản có sẵn, chạy mô phỏng, định biên, giám sát, xuất báo cáo.
/// Không có mục sửa tham số, kiểm chứng hay khảo sát độ nhạy.
/// </summary>
public sealed class ManagerMenuView : RoleMenuView
{
    public ManagerMenuView(SimulationController controller) : base(controller)
    {
    }

    protected override string Title => "QUẢN LÝ PHÒNG GIAO DỊCH";

    protected override IReadOnlyList<MenuItem> BuildItems() => new List<MenuItem>
    {
        new("1", "Chọn kịch bản vận hành", LoadScenarioAction),
        new("2", "Chạy mô phỏng một ngày/ca", RunSimulationAction),
        new("3", "Cần mở tối thiểu bao nhiêu quầy?", FindMinimumCountersAction),
        new("4", "Xem SLA và cảnh báo quá tải", MonitoringAction),
        new("5", "Xuất báo cáo CSV", ExportAction),
    };

    protected override void ShowScenario(ScenarioConfig scenario) => ResultPrinter.PrintManagerScenario(scenario);
}
