using BankQueueSimulation.Domain.Counters;
using BankQueueSimulation.Domain.Customers;
using BankQueueSimulation.Domain.Models;

namespace BankQueueSimulation.Tests;

/// <summary>Kịch bản mẫu dùng chung cho kiểm thử (khớp config/scenarios/normal-hours.json).</summary>
public static class TestScenarios
{
    public static ScenarioConfig Normal(double durationMinutes = 480, int replications = 30) =>
        new("Gio thuong (test)", 1.0, 0.25, 5, durationMinutes,
            new List<CustomerSegment>
            {
                new("REGULAR", "Phổ thông", 0.70, 10),
                new("VIP", "VIP", 0.20, 5),
                new("SME", "Doanh nghiệp nhỏ và vừa", 0.10, 8),
            },
            new List<CounterType>
            {
                new("TELLER", "Giao dịch viên", 4, 0.85, "GDV"),
                new("SUPPORT", "Quầy hỗ trợ", 1, 0.60, "HT"),
            },
            2.0, replications, 2026);

    /// <summary>Kịch bản tối giản: một phân khúc, một loại quầy.</summary>
    public static ScenarioConfig Single(double arrivalRate, double serviceRate, int counterCount, double durationMinutes) =>
        new("Don gian (test)", arrivalRate, serviceRate, counterCount, durationMinutes,
            new List<CustomerSegment> { new("REGULAR", "Phổ thông", 1.0, 10) },
            new List<CounterType> { new("TELLER", "Giao dịch viên", counterCount, 0.85, "Q") },
            2.0, 10, 1);
}
