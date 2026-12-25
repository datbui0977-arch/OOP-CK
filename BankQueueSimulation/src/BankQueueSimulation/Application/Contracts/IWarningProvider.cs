namespace BankQueueSimulation.Application.Contracts;

/// <summary>
/// Nguồn cảnh báo cho màn hình giám sát. Bộ điều khiển gom cảnh báo từ mọi nguồn mà không cần biết lớp cụ thể,
/// nên thêm loại cảnh báo mới chỉ cần thêm một lớp và đăng ký ở Program.
/// </summary>
public interface IWarningProvider
{
    IReadOnlyList<string> GetWarnings();
}
