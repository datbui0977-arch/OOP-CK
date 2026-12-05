using BankQueueSimulation.Domain.Customers;
using BankQueueSimulation.Domain.Events;
using BankQueueSimulation.Domain.Models;

namespace BankQueueSimulation.Application.Contracts;

/// <summary>
/// OBSERVER: bộ máy mô phỏng (Subject, TV1) báo tin qua interface này; các bên theo dõi (TV2) tự quyết định làm gì.
/// Bộ máy không biết có bao nhiêu observer hay chúng làm gì.
/// </summary>
public interface ISimulationObserver
{
    /// <summary>Bắt đầu một phiên mới.</summary>
    void OnSimulationStarted(ScenarioConfig scenario, int seed);

    /// <summary>Vừa xử lý xong một sự kiện; kèm trạng thái sau sự kiện.</summary>
    void OnEventProcessed(DiscreteEvent processedEvent, int queueLength, int busyCounters);

    /// <summary>Một khách được gọi vào quầy sau khi chờ <paramref name="waitMinutes"/> phút.</summary>
    void OnServiceStarted(Customer customer, string counterCode, double waitMinutes, double now);

    /// <summary>Phiên kết thúc, kèm bảng chỉ số.</summary>
    void OnSimulationCompleted(SimulationMetrics metrics);
}
