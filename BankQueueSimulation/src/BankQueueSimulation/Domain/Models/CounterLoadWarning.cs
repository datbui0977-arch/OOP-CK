namespace BankQueueSimulation.Domain.Models;

/// <summary>Cảnh báo một quầy có hệ số sử dụng vượt ngưỡng của loại quầy (BR-07).</summary>
public sealed class CounterLoadWarning
{
    public CounterLoadWarning(string counterCode, string counterTypeName, double utilization, double threshold)
    {
        CounterCode = counterCode;
        CounterTypeName = counterTypeName;
        Utilization = utilization;
        Threshold = threshold;
    }

    public string CounterCode { get; }

    public string CounterTypeName { get; }

    public double Utilization { get; }

    public double Threshold { get; }

    public override string ToString() =>
        $"Quầy {CounterCode} ({CounterTypeName}) bận {Utilization:P1} > ngưỡng {Threshold:P0}";
}
