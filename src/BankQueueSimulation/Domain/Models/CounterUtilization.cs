using BankQueueSimulation.Domain.Counters;

namespace BankQueueSimulation.Domain.Models;

/// <summary>Hệ số sử dụng thực tế ρ̄_k của một quầy trong phiên.</summary>
public sealed class CounterUtilization
{
    public CounterUtilization(string counterCode, CounterType type, double utilization)
    {
        CounterCode = counterCode;
        Type = type ?? throw new ArgumentNullException(nameof(type));
        Utilization = utilization;
    }

    public string CounterCode { get; }

    public CounterType Type { get; }

    /// <summary>ρ̄_k = thời gian bận / T.</summary>
    public double Utilization { get; }
}
