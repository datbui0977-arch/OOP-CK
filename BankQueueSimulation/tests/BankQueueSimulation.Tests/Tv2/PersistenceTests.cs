using BankQueueSimulation.Application.Contracts;
using BankQueueSimulation.Application.Coordination;
using BankQueueSimulation.Application.Simulation;
using BankQueueSimulation.Domain.Exceptions;
using BankQueueSimulation.Domain.Models;
using BankQueueSimulation.Persistence;

namespace BankQueueSimulation.Tests.Tv2;

public class PersistenceTests
{
    [Fact] // T2-13
    public void JsonRepository_LoadsSampleScenarios_ByRelativePath()
    {
        var repo = new JsonConfigRepository(new AppPaths(AppContext.BaseDirectory));

        var names = repo.ListAvailableScenarios();
        Assert.Contains("normal-hours.json", names);
        Assert.Contains("peak-hours.json", names);
        Assert.Contains("invalid-segments.json", names);

        ScenarioConfig normal = repo.LoadScenario("normal-hours.json");
        Assert.Equal(1.0, normal.ArrivalRate);
        Assert.Equal(5, normal.CounterCount);
        Assert.Equal(3, normal.Segments.Count);
        Assert.Equal("GDV", normal.CounterTypes[0].CodePrefix);
        new ScenarioValidator().Validate(normal);

        ScenarioConfig invalid = repo.LoadScenario("invalid-segments.json");
        Assert.Throws<InvalidScenarioConfigException>(() => new ScenarioValidator().Validate(invalid));
        Assert.Throws<InvalidScenarioConfigException>(() => repo.LoadScenario("../normal-hours.json"));
        Assert.Throws<InvalidScenarioConfigException>(() => repo.LoadScenario("khong-co.json"));
    }

    [Fact] // T2-14
    public void CsvExporter_WritesFilesUnderOutputFolder()
    {
        string root = Path.Combine(Path.GetTempPath(), "bqs-test-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(root);
        try
        {
            var engine = new SimulationEngine(new ScenarioCounterFactory(), new ScenarioCustomerFactory(),
                new ExponentialDistribution(), new ExponentialDistribution(), Array.Empty<ISimulationObserver>());
            SimulationMetrics metrics = engine.Run(TestScenarios.Normal(durationMinutes: 60), 5);
            var entries = new List<EventLogEntry> { new(1.25, "ĐẾN", "Khách VIP #1, có dấu phẩy", 0, 1) };
            var exporter = new CsvReportExporter(new AppPaths(root));

            string metricsPath = exporter.ExportMetrics(metrics, Array.Empty<SegmentSlaStatistics>(),
                new[] { "Cảnh báo thử" }, "output");
            string logPath = exporter.ExportEventLog(entries, "output");

            Assert.StartsWith("output", metricsPath);
            string metricsText = File.ReadAllText(Path.Combine(root, metricsPath));
            Assert.Contains("Wq_phut", metricsText);
            Assert.Contains("GDV-01", metricsText);
            string[] logLines = File.ReadAllLines(Path.Combine(root, logPath));
            Assert.Equal(2, logLines.Length);
            Assert.Contains("\"Khách VIP #1, có dấu phẩy\"", logLines[1]);
        }
        finally
        {
            Directory.Delete(root, recursive: true);
        }
    }
}
