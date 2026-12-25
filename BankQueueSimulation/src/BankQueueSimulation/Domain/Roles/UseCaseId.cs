namespace BankQueueSimulation.Domain.Roles;

/// <summary>Tám ca sử dụng của hệ thống, dùng để kiểm tra phân quyền (BR-08).</summary>
public enum UseCaseId
{
    UC01RunSimulation = 1,
    UC02ValidateAgainstErlangC = 2,
    UC03FindMinimumCounters = 3,
    UC04SensitivityAnalysis = 4,
    UC05LoadScenario = 5,
    UC06CoordinateSession = 6,
    UC07MonitorEvents = 7,
    UC08ExportReport = 8,
}
