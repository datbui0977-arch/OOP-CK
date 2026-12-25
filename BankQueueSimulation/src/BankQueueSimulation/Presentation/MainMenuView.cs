using BankQueueSimulation.Application.Coordination;
using BankQueueSimulation.Domain.Roles;

namespace BankQueueSimulation.Presentation;

/// <summary>Màn hình đầu: chọn vai trò rồi mở menu tương ứng (UC-06).</summary>
public sealed class MainMenuView
{
    private readonly SimulationController _controller;

    public MainMenuView(SimulationController controller)
    {
        _controller = controller ?? throw new ArgumentNullException(nameof(controller));
    }

    public void Run()
    {
        Console.WriteLine("MÔ PHỎNG HÀNG ĐỢI M/M/c - BỘ PHẬN CHĂM SÓC KHÁCH HÀNG NGÂN HÀNG");
        while (true)
        {
            Console.WriteLine("\nChọn vai trò:");
            Console.WriteLine(" 1. Chuyên viên phân tích vận hành");
            Console.WriteLine(" 2. Quản lý phòng giao dịch");
            Console.WriteLine(" 0. Thoát");
            int choice = ConsoleInput.ReadInt("Chọn: ", 0, 2);
            if (choice == 0)
            {
                return;
            }

            UserRole role = choice == 1 ? new OperationsAnalystRole() : new BranchManagerRole();
            _controller.SelectRole(role);
            RoleMenuView view = choice == 1 ? new AnalystMenuView(_controller) : new ManagerMenuView(_controller);
            view.Run();
        }
    }
}
