using BankQueueSimulation.Application.Contracts;
using BankQueueSimulation.Domain.Models;
using BankQueueSimulation.Domain.Roles;

namespace BankQueueSimulation.Application.Coordination;

/// <summary>
/// Bộ điều khiển trung tâm (UC-06): giao diện chỉ gọi lớp này. Mỗi hàm ứng với một ca sử dụng
/// và kiểm tra quyền của vai trò hiện tại trước khi làm (BR-08). Phân hệ TV1 chỉ được gọi qua ISimulationRunner.
/// </summary>
public sealed class SimulationController
{
    private const string OutputDirectory = "output";
    private const int RecentEventCount = 15;

    private readonly IConfigRepository _repository;
    private readonly ScenarioValidator _validator;
    private readonly ISimulationRunner _runner;
    private readonly IReportExporter _exporter;
    private readonly EventLogObserver _eventLog;
    private readonly SlaMonitorObserver _slaMonitor;
    private readonly List<IWarningProvider> _warningProviders;

    private UserRole? _role;

    public SimulationController(IConfigRepository repository, ScenarioValidator validator, ISimulationRunner runner,
        IReportExporter exporter, EventLogObserver eventLog, SlaMonitorObserver slaMonitor,
        IEnumerable<IWarningProvider> warningProviders)
    {
        _repository = repository ?? throw new ArgumentNullException(nameof(repository));
        _validator = validator ?? throw new ArgumentNullException(nameof(validator));
        _runner = runner ?? throw new ArgumentNullException(nameof(runner));
        _exporter = exporter ?? throw new ArgumentNullException(nameof(exporter));
        _eventLog = eventLog ?? throw new ArgumentNullException(nameof(eventLog));
        _slaMonitor = slaMonitor ?? throw new ArgumentNullException(nameof(slaMonitor));
        _warningProviders = (warningProviders ?? throw new ArgumentNullException(nameof(warningProviders))).ToList();
    }

    public UserRole? CurrentRole => _role;

    public ScenarioConfig? CurrentScenario { get; private set; }

    public SimulationMetrics? LastMetrics { get; private set; }

    /// <summary>UC-06: chọn vai trò làm việc; đổi vai trò thì xóa kịch bản và kết quả cũ.</summary>
    public void SelectRole(UserRole role)
    {
        _role = role ?? throw new ArgumentNullException(nameof(role));
        CurrentScenario = null;
        LastMetrics = null;
    }

    /// <summary>UC-05: danh sách kịch bản có sẵn.</summary>
    public IReadOnlyList<string> ListScenarios()
    {
        Authorize(UseCaseId.UC05LoadScenario);
        return _repository.ListAvailableScenarios();
    }

    /// <summary>UC-05: nạp và kiểm tra kịch bản (BR-05).</summary>
    public ScenarioConfig LoadScenario(string fileName)
    {
        Authorize(UseCaseId.UC05LoadScenario);
        ScenarioConfig scenario = _repository.LoadScenario(fileName);
        _validator.Validate(scenario);
        CurrentScenario = scenario;
        LastMetrics = null;
        return scenario;
    }

    /// <summary>UC-05 (mở rộng): sửa trực tiếp λ, μ, c, T - chỉ chuyên viên (BR-08).</summary>
    public ScenarioConfig OverrideParameters(double arrivalRate, double serviceRate, int counterCount, double durationMinutes)
    {
        Authorize(UseCaseId.UC05LoadScenario);
        CurrentRoleOrThrow().EnsureCanEditRawParameters();
        ScenarioConfig changed = RequireScenario().WithParameters(arrivalRate, serviceRate, counterCount, durationMinutes);
        _validator.Validate(changed);
        CurrentScenario = changed;
        LastMetrics = null;
        return changed;
    }

    /// <summary>UC-01: chạy một phiên mô phỏng.</summary>
    public SimulationMetrics RunSimulation()
    {
        Authorize(UseCaseId.UC01RunSimulation);
        LastMetrics = _runner.RunSingle(RequireScenario());
        return LastMetrics;
    }

    /// <summary>UC-02: kiểm chứng với Erlang C (chỉ chuyên viên).</summary>
    public ValidationReport RunValidation()
    {
        Authorize(UseCaseId.UC02ValidateAgainstErlangC);
        return _runner.RunValidation(RequireScenario());
    }

    /// <summary>UC-03: tìm số quầy tối thiểu.</summary>
    public StaffingRecommendation FindMinimumCounters()
    {
        Authorize(UseCaseId.UC03FindMinimumCounters);
        return _runner.FindMinimumCounters(RequireScenario());
    }

    /// <summary>UC-04: khảo sát độ nhạy, quét λ trên [λ_min, λ_max] bước Δλ (chỉ chuyên viên, BR-01 cho cả dải).</summary>
    public IReadOnlyList<SensitivityPoint> RunSensitivity(double lambdaMin, double lambdaMax, double lambdaStep)
    {
        Authorize(UseCaseId.UC04SensitivityAnalysis);
        return _runner.RunSensitivity(RequireScenario(), lambdaMin, lambdaMax, lambdaStep);
    }

    /// <summary>UC-07: nhật ký, SLA và cảnh báo của phiên gần nhất.</summary>
    public MonitoringSummary GetMonitoringSummary()
    {
        Authorize(UseCaseId.UC07MonitorEvents);
        RequireMetrics();
        IReadOnlyList<EventLogEntry> entries = _eventLog.Entries;
        var recent = entries.Skip(Math.Max(0, entries.Count - RecentEventCount)).ToList();
        var warnings = _warningProviders.SelectMany(p => p.GetWarnings()).ToList();
        return new MonitoringSummary(entries.Count, recent, _slaMonitor.GetStatistics(), warnings);
    }

    /// <summary>UC-08: xuất báo cáo của phiên gần nhất; trả về các đường dẫn tương đối đã ghi.</summary>
    public IReadOnlyList<string> ExportReport()
    {
        Authorize(UseCaseId.UC08ExportReport);
        SimulationMetrics metrics = RequireMetrics();
        var warnings = _warningProviders.SelectMany(p => p.GetWarnings()).ToList();
        string metricsFile = _exporter.ExportMetrics(metrics, _slaMonitor.GetStatistics(), warnings, OutputDirectory);
        string logFile = _exporter.ExportEventLog(_eventLog.Entries, OutputDirectory);
        return new[] { metricsFile, logFile };
    }

    private void Authorize(UseCaseId useCase)
    {
        CurrentRoleOrThrow().EnsureCanPerform(useCase);
        // UC-06: mọi thao tác đều qua bộ điều phối theo vai trò.
        CurrentRoleOrThrow().EnsureCanPerform(UseCaseId.UC06CoordinateSession);
    }

    private UserRole CurrentRoleOrThrow() =>
        _role ?? throw new InvalidOperationException("Chưa chọn vai trò làm việc");

    private ScenarioConfig RequireScenario() =>
        CurrentScenario ?? throw new InvalidOperationException("Chưa nạp kịch bản (chọn mục nạp kịch bản trước)");

    private SimulationMetrics RequireMetrics() =>
        LastMetrics ?? throw new InvalidOperationException("Chưa có phiên mô phỏng nào (chạy mô phỏng trước)");
}
