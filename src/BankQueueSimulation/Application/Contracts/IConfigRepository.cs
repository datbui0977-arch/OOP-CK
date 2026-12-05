using BankQueueSimulation.Domain.Models;

namespace BankQueueSimulation.Application.Contracts;

/// <summary>
/// Kho kịch bản (TV2 cài đặt ở tầng Persistence). Chỉ đọc và chuyển dữ liệu thành đối tượng;
/// kiểm tra BR-05 là việc của ScenarioValidator.
/// </summary>
public interface IConfigRepository
{
    /// <summary>Tên các file kịch bản có sẵn (không kèm thư mục).</summary>
    IReadOnlyList<string> ListAvailableScenarios();

    /// <summary>Đọc kịch bản theo tên file trong thư mục config/scenarios.</summary>
    ScenarioConfig LoadScenario(string fileName);
}
