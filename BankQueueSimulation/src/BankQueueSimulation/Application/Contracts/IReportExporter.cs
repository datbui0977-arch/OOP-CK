using BankQueueSimulation.Domain.Models;

namespace BankQueueSimulation.Application.Contracts;

/// <summary>Xuất báo cáo (UC-08). Định dạng cụ thể (CSV, ...) do lớp cài đặt quyết định.</summary>
public interface IReportExporter
{
    string FormatName { get; }

    /// <summary>Ghi bảng chỉ số, SLA và cảnh báo; trả về đường dẫn tương đối của file đã ghi.</summary>
    string ExportMetrics(SimulationMetrics metrics, IReadOnlyList<SegmentSlaStatistics> slaStatistics,
        IReadOnlyList<string> warnings, string relativeDirectory);

    /// <summary>Ghi nhật ký sự kiện; trả về đường dẫn tương đối của file đã ghi.</summary>
    string ExportEventLog(IReadOnlyList<EventLogEntry> entries, string relativeDirectory);
}
