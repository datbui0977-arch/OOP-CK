namespace BankQueueSimulation.Domain.Exceptions;

/// <summary>
/// Lớp cha của mọi ngoại lệ nghiệp vụ. Tầng Presentation chỉ cần bắt kiểu này
/// để báo lỗi thống nhất rồi cho người dùng thao tác tiếp.
/// </summary>
public abstract class BankQueueException : Exception
{
    protected BankQueueException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}
