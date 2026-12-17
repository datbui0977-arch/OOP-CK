namespace BankQueueSimulation.Application.Contracts;

/// <summary>
/// STRATEGY (TV1): thuật toán sinh khoảng thời gian ngẫu nhiên, tách khỏi vòng lặp mô phỏng.
/// Không lưu trạng thái: nhận tốc độ (λ hoặc μ) và bộ sinh số ngẫu nhiên ở mỗi lần gọi.
/// </summary>
public interface IDistribution
{
    /// <summary>Tên phân phối để hiển thị.</summary>
    string Name { get; }

    /// <summary>Sinh một khoảng thời gian (phút) có trung bình 1/rate.</summary>
    double Sample(double rate, Random rng);

    /// <summary>Giá trị trung bình lý thuyết của khoảng thời gian.</summary>
    double GetMean(double rate);
}
