using System.Globalization;
using System.Text;
using BankQueueSimulation.Application.Contracts;
using BankQueueSimulation.Domain.Models;

namespace BankQueueSimulation.Persistence;

/// <summary>Xuất báo cáo CSV (UTF-8 có BOM để Excel đọc đúng tiếng Việt, số dùng dấu chấm thập phân).</summary>
public sealed class CsvReportExporter : IReportExporter
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    private readonly AppPaths _paths;

    public CsvReportExporter(AppPaths paths)
    {
        _paths = paths ?? throw new ArgumentNullException(nameof(paths));
    }

    public string FormatName => "CSV";

    public string ExportMetrics(SimulationMetrics metrics, IReadOnlyList<SegmentSlaStatistics> slaStatistics,
        IReadOnlyList<string> warnings, string relativeDirectory)
    {
        ArgumentNullException.ThrowIfNull(metrics);
        var sb = new StringBuilder();
        sb.AppendLine("muc,chi_so,gia_tri");
        Row(sb, "tong_quan", "thoi_luong_phut", metrics.DurationMinutes);
        Row(sb, "tong_quan", "hat_giong", metrics.Seed);
        Row(sb, "tong_quan", "so_khach_den", metrics.ArrivedCount);
        Row(sb, "tong_quan", "so_khach_duoc_phuc_vu", metrics.StartedCount);
        Row(sb, "tong_quan", "so_khach_hoan_tat", metrics.CompletedCount);
        Row(sb, "tong_quan", "Wq_phut", metrics.AvgWaitInQueue);
        Row(sb, "tong_quan", "Lq", metrics.AvgQueueLength);
        Row(sb, "tong_quan", "W_phut", metrics.AvgTimeInSystem);
        Row(sb, "tong_quan", "L", metrics.AvgNumberInSystem);
        Row(sb, "tong_quan", "rho", metrics.AvgUtilization);
        Row(sb, "tong_quan", "hang_cho_dai_nhat", metrics.MaxQueueLength);
        foreach (CounterUtilization c in metrics.CounterStats)
        {
            Row(sb, "quay", c.CounterCode, c.Utilization);
        }
        foreach (SegmentSlaStatistics s in slaStatistics ?? Array.Empty<SegmentSlaStatistics>())
        {
            Row(sb, "sla_" + s.SegmentCode, "da_phuc_vu", s.ServedCount);
            Row(sb, "sla_" + s.SegmentCode, "vi_pham", s.ViolatedCount);
            Row(sb, "sla_" + s.SegmentCode, "ty_le_vi_pham", s.ViolationRate);
        }
        foreach (string w in warnings ?? Array.Empty<string>())
        {
            sb.Append("canh_bao,,").AppendLine(Escape(w));
        }
        return Write(sb, relativeDirectory, "metrics");
    }

    public string ExportEventLog(IReadOnlyList<EventLogEntry> entries, string relativeDirectory)
    {
        ArgumentNullException.ThrowIfNull(entries);
        var sb = new StringBuilder();
        sb.AppendLine("thoi_diem,loai,mo_ta,so_khach_cho,so_quay_ban");
        foreach (EventLogEntry e in entries)
        {
            sb.Append(e.Time.ToString("F4", Inv)).Append(',')
              .Append(Escape(e.Kind)).Append(',')
              .Append(Escape(e.Description)).Append(',')
              .Append(e.QueueLength.ToString(Inv)).Append(',')
              .AppendLine(e.BusyCounters.ToString(Inv));
        }
        return Write(sb, relativeDirectory, "event-log");
    }

    private string Write(StringBuilder content, string relativeDirectory, string prefix)
    {
        string dir = _paths.Resolve(relativeDirectory);
        Directory.CreateDirectory(dir);
        string fileName = $"{prefix}_{DateTime.Now:yyyyMMdd_HHmmss_fff}.csv";
        string full = Path.Combine(dir, fileName);
        File.WriteAllText(full, content.ToString(), new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
        return _paths.ToRelative(full);
    }

    private static void Row(StringBuilder sb, string group, string name, double value) =>
        sb.Append(group).Append(',').Append(Escape(name)).Append(',').AppendLine(value.ToString("G6", Inv));

    private static string Escape(string text) =>
        text.Contains(',') || text.Contains('"') || text.Contains('\n')
            ? "\"" + text.Replace("\"", "\"\"") + "\""
            : text;
}
