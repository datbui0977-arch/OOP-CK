using BankQueueSimulation.Application.Contracts;
using BankQueueSimulation.Application.Coordination;
using BankQueueSimulation.Application.Simulation;
using BankQueueSimulation.Persistence;
using BankQueueSimulation.Presentation;

namespace BankQueueSimulation;

/// <summary>
/// Composition Root: nơi duy nhất biết các lớp cụ thể và lắp chúng với nhau.
/// Đổi phân phối, nhà máy, observer hay định dạng báo cáo chỉ cần sửa ở đây.
/// </summary>
public static class Program
{
    public static int Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.InputEncoding = System.Text.Encoding.UTF8;

        try
        {
            var paths = new AppPaths();

            // Observer (TV2): các bên theo dõi bộ máy mô phỏng.
            var eventLog = new EventLogObserver();
            var slaMonitor = new SlaMonitorObserver();
            var loadMonitor = new CounterLoadMonitorObserver();
            var queueAlert = new QueueLengthAlertObserver(threshold: 10);
            var observers = new ISimulationObserver[] { eventLog, slaMonitor, loadMonitor, queueAlert };
            var warningProviders = new IWarningProvider[] { slaMonitor, loadMonitor, queueAlert };

            // Strategy (TV1): phân phối mũ cho cả dòng đến và thời gian phục vụ (M/M/c).
            // Thử M/D/c: thay serviceDistribution bằng new DeterministicDistribution().
            IDistribution arrivalDistribution = new ExponentialDistribution();
            IDistribution serviceDistribution = new ExponentialDistribution();

            // Factory (TV2): tạo khách và quầy theo kịch bản.
            var engine = new SimulationEngine(new ScenarioCounterFactory(), new ScenarioCustomerFactory(),
                arrivalDistribution, serviceDistribution, observers);
            ISimulationRunner runner = new SimulationRunner(engine, new ErlangCCalculator());

            var controller = new SimulationController(new JsonConfigRepository(paths), new ScenarioValidator(),
                runner, new CsvReportExporter(paths), eventLog, slaMonitor, warningProviders);

            new MainMenuView(controller).Run();
            Console.WriteLine("Tạm biệt!");
            return 0;
        }
        catch (EndOfInputException)
        {
            Console.WriteLine("\nHết dữ liệu nhập - kết thúc chương trình.");
            return 0;
        }
        catch (Exception ex)
        {
            // Lưới an toàn cuối cùng: lỗi ngoài dự kiến, in ngắn gọn thay vì để chương trình đổ vỡ.
            Console.Error.WriteLine($"Lỗi không mong đợi: {ex.GetType().Name}: {ex.Message}");
            return 1;
        }
    }
}
