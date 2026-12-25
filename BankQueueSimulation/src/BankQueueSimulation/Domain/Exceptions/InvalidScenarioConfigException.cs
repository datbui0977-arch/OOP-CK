namespace BankQueueSimulation.Domain.Exceptions;

/// <summary>BR-05: kịch bản sai cơ cấu (Σp_i ≠ 1, Σc_j ≠ c...) hoặc file cấu hình hỏng/không tồn tại.</summary>
public sealed class InvalidScenarioConfigException : BankQueueException
{
    public InvalidScenarioConfigException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}
