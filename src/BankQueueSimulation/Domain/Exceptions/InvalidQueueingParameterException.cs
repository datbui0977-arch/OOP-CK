namespace BankQueueSimulation.Domain.Exceptions;

/// <summary>BR-01: tham số λ, μ, c, T, R ngoài miền hợp lệ hoặc hệ thống không ổn định (ρ ≥ 1).</summary>
public sealed class InvalidQueueingParameterException : BankQueueException
{
    public InvalidQueueingParameterException(string message) : base(message)
    {
    }
}
