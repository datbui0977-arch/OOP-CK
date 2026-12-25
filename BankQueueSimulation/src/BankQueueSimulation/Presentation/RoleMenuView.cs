using BankQueueSimulation.Application.Coordination;
using BankQueueSimulation.Domain.Exceptions;
using BankQueueSimulation.Domain.Models;

namespace BankQueueSimulation.Presentation;

/// <summary>
/// Khung chung của menu theo vai trò (Template Method): vòng lặp menu và xử lý lỗi viết một lần ở đây;
/// lớp con chỉ khai báo mục menu của vai trò mình và cách hiển thị kịch bản.
/// Mọi lỗi nghiệp vụ được bắt tại một chỗ duy nhất trong <see cref="Run"/>.
/// </summary>
public abstract class RoleMenuView
{
    protected RoleMenuView(SimulationController controller)
    {
        Controller = controller ?? throw new ArgumentNullException(nameof(controller));
    }

    protected SimulationController Controller { get; }

    protected abstract string Title { get; }

    protected abstract IReadOnlyList<MenuItem> BuildItems();

    /// <summary>Cách hiển thị kịch bản sau khi nạp (quản lý không cần xem tham số toán học).</summary>
    protected abstract void ShowScenario(ScenarioConfig scenario);

    public void Run()
    {
        IReadOnlyList<MenuItem> items = BuildItems();
        while (true)
        {
            Console.WriteLine($"\n===== {Title} =====");
            string scenarioName = Controller.CurrentScenario?.Name ?? "(chưa nạp)";
            Console.WriteLine($"Kịch bản hiện tại: {scenarioName}");
            foreach (MenuItem item in items)
            {
                Console.WriteLine($" {item.Key}. {item.Label}");
            }
            Console.WriteLine(" 0. Quay lại chọn vai trò");

            string choice = ConsoleInput.ReadLine("Chọn: ");
            if (choice == "0")
            {
                return;
            }
            MenuItem? selected = items.FirstOrDefault(i => i.Key == choice);
            if (selected is null)
            {
                Console.WriteLine("  Lựa chọn không có trong menu.");
                continue;
            }

            try
            {
                selected.Action();
            }
            catch (UnauthorizedRoleActionException ex)
            {
                Console.WriteLine($"  [Từ chối] {ex.Message}");
            }
            catch (BankQueueException ex)
            {
                Console.WriteLine($"  [Lỗi dữ liệu] {ex.Message}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"  [Chưa thể thực hiện] {ex.Message}");
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                Console.WriteLine($"  [Lỗi file] {ex.Message}");
            }
        }
    }

    // ----- Các hành động dùng chung cho cả hai vai trò -----

    protected void LoadScenarioAction()
    {
        IReadOnlyList<string> files = Controller.ListScenarios();
        if (files.Count == 0)
        {
            Console.WriteLine("  Không có file kịch bản nào trong config/scenarios.");
            return;
        }
        for (int i = 0; i < files.Count; i++)
        {
            Console.WriteLine($"  {i + 1}. {files[i]}");
        }
        int index = ConsoleInput.ReadInt("  Chọn kịch bản: ", 1, files.Count);
        ScenarioConfig scenario = Controller.LoadScenario(files[index - 1]);
        ShowScenario(scenario);
    }

    protected void RunSimulationAction() => ResultPrinter.PrintMetrics(Controller.RunSimulation());

    protected void FindMinimumCountersAction() => ResultPrinter.PrintStaffing(Controller.FindMinimumCounters());

    protected void MonitoringAction() => ResultPrinter.PrintMonitoring(Controller.GetMonitoringSummary());

    protected void ExportAction()
    {
        foreach (string path in Controller.ExportReport())
        {
            Console.WriteLine($"  Đã ghi {path}");
        }
    }
}
