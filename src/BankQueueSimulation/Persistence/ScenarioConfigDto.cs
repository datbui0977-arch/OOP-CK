namespace BankQueueSimulation.Persistence;

/// <summary>
/// Đối tượng trung gian khớp đúng cấu trúc file JSON. Tách khỏi ScenarioConfig để Domain không phụ thuộc định dạng file.
/// </summary>
public sealed class ScenarioConfigDto
{
    public string Name { get; set; } = string.Empty;

    public double ArrivalRate { get; set; }

    public double ServiceRate { get; set; }

    public int CounterCount { get; set; }

    public double DurationMinutes { get; set; }

    public double TargetMaxWaitMinutes { get; set; }

    public int Replications { get; set; }

    public int BaseSeed { get; set; }

    public List<SegmentDto> Segments { get; set; } = new();

    public List<CounterTypeDto> CounterTypes { get; set; } = new();

    public sealed class SegmentDto
    {
        public string Code { get; set; } = string.Empty;

        public string DisplayName { get; set; } = string.Empty;

        public double Proportion { get; set; }

        public double SlaMaxWaitMinutes { get; set; }
    }

    public sealed class CounterTypeDto
    {
        public string Code { get; set; } = string.Empty;

        public string DisplayName { get; set; } = string.Empty;

        public string? CodePrefix { get; set; }

        public int Count { get; set; }

        public double WarnThreshold { get; set; }
    }
}
