namespace BankQueueSimulation.Domain.Models;

/// <summary>So sánh một chỉ số giữa mô phỏng và lý thuyết Erlang C.</summary>
public sealed class MetricComparison
{
    public MetricComparison(string name, double simulated, double theoretical)
    {
        Name = name;
        Simulated = simulated;
        Theoretical = theoretical;
    }

    public string Name { get; }

    public double Simulated { get; }

    public double Theoretical { get; }

    /// <summary>ε = |mô phỏng - lý thuyết| / lý thuyết.</summary>
    public double RelativeError => Theoretical == 0 ? 0 : Math.Abs(Simulated - Theoretical) / Theoretical;
}
