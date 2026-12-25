using BankQueueSimulation.Domain.Models;

namespace BankQueueSimulation.Presentation;

/// <summary>In kết quả ra màn hình. Chỉ hiển thị, không tính toán.</summary>
public static class ResultPrinter
{
    public static void PrintScenario(ScenarioConfig s)
    {
        Console.WriteLine($"\nKịch bản: {s.Name}");
        Console.WriteLine($"  λ = {s.ArrivalRate:0.###} khách/phút, μ = {s.ServiceRate:0.###} khách/phút/quầy, c = {s.CounterCount}, T = {s.DurationMinutes:0.#} phút");
        Console.WriteLine($"  ρ = λ/(cμ) = {s.TrafficIntensity:0.0000}, X = {s.TargetMaxWaitMinutes:0.##} phút, R = {s.Replications}, hạt giống = {s.BaseSeed}");
        Console.WriteLine("  Phân khúc: " + string.Join("; ", s.Segments.Select(x =>
            $"{x.DisplayName} {x.Proportion:P0}, SLA {x.SlaMaxWaitMinutes:0.#}'")));
        Console.WriteLine("  Loại quầy: " + string.Join("; ", s.CounterTypes.Select(t =>
            $"{t.DisplayName} x{t.Count}, ngưỡng tải {t.WarnThreshold:P0}")));
    }

    public static void PrintManagerScenario(ScenarioConfig s)
    {
        Console.WriteLine($"\nKịch bản: {s.Name} - {s.CounterCount} quầy, phiên {s.DurationMinutes:0} phút");
        Console.WriteLine("  Phân khúc: " + string.Join("; ", s.Segments.Select(x =>
            $"{x.DisplayName} (chờ tối đa {x.SlaMaxWaitMinutes:0.#} phút)")));
    }

    public static void PrintMetrics(SimulationMetrics m)
    {
        Console.WriteLine($"\nKẾT QUẢ PHIÊN MÔ PHỎNG (T = {m.DurationMinutes:0.#} phút, hạt giống {m.Seed})");
        Console.WriteLine($"  Khách đến: {m.ArrivedCount} (" + string.Join(", ",
            m.ArrivedBySegment.Select(kv => $"{kv.Key} {kv.Value}")) + ")");
        Console.WriteLine($"  Được phục vụ: {m.StartedCount}, đã rời quầy: {m.CompletedCount}, hàng dài nhất: {m.MaxQueueLength}");
        Console.WriteLine($"  W̄q = {m.AvgWaitInQueue:0.000} phút   L̄q = {m.AvgQueueLength:0.000}");
        Console.WriteLine($"  W̄  = {m.AvgTimeInSystem:0.000} phút   L̄  = {m.AvgNumberInSystem:0.000}   ρ̄ = {m.AvgUtilization:0.000}");
        Console.WriteLine("  Hệ số sử dụng từng quầy: " + string.Join("  ",
            m.CounterStats.Select(c => $"{c.CounterCode} {c.Utilization:P0}")));
    }

    public static void PrintValidation(ValidationReport r)
    {
        Console.WriteLine($"\nKIỂM CHỨNG {r.Replications} PHIÊN VỚI ERLANG C");
        Console.WriteLine($"  {"Chỉ số",-12}{"Mô phỏng",12}{"Lý thuyết",12}{"Sai số",10}");
        foreach (MetricComparison c in r.Comparisons)
        {
            Console.WriteLine($"  {c.Name,-12}{c.Simulated,12:0.0000}{c.Theoretical,12:0.0000}{c.RelativeError,10:P1}");
        }
        Console.WriteLine($"  KTC 95% của W̄q: {r.MeanWq:0.000} ± {r.WqHalfWidth95:0.000} phút → lý thuyết " +
            (r.TheoryInsideConfidenceInterval ? "NẰM TRONG khoảng" : "nằm ngoài khoảng (phiên ngắn có sai lệch khởi động)"));
        Console.WriteLine($"  P0 = {r.Theory.EmptyProbability:0.0000}, xác suất phải chờ C = {r.Theory.WaitProbability:0.0000}");
    }

    public static void PrintStaffing(StaffingRecommendation r)
    {
        Console.WriteLine($"\nĐỊNH BIÊN: cần tối thiểu {r.MinimumCounters} quầy để thời gian chờ TB ≤ {r.TargetMaxWait:0.##} phút");
        Console.WriteLine($"  {"c",4}{"ρ",9}{"Wq lý thuyết",15}  Đạt?");
        foreach (StaffingOption o in r.Options)
        {
            Console.WriteLine($"  {o.CounterCount,4}{o.Rho,9:0.000}{o.TheoreticalWq,15:0.000}  {(o.MeetsTarget ? "đạt" : "-")}");
        }
        if (r.SimulatedWqAtMinimum is double sim)
        {
            Console.WriteLine($"  Đối chiếu một phiên mô phỏng với {r.MinimumCounters} quầy: W̄q = {sim:0.000} phút");
        }
    }

    public static void PrintSensitivity(IReadOnlyList<SensitivityPoint> points)
    {
        Console.WriteLine("\nKHẢO SÁT ĐỘ NHẠY THEO λ");
        Console.WriteLine($"  {"λ",8}{"ρ",9}{"Wq lý thuyết",15}{"Wq mô phỏng",14}");
        foreach (SensitivityPoint p in points)
        {
            string theory = p.IsStable ? p.TheoreticalWq.ToString("0.000") : "không ổn định";
            string sim = p.IsStable ? p.SimulatedWq.ToString("0.000") : "-";
            Console.WriteLine($"  {p.ArrivalRate,8:0.###}{p.Rho,9:0.000}{theory,15}{sim,14}");
        }
    }

    public static void PrintMonitoring(MonitoringSummary s)
    {
        Console.WriteLine($"\nGIÁM SÁT PHIÊN GẦN NHẤT ({s.EventCount} sự kiện, in {s.RecentEvents.Count} sự kiện cuối)");
        foreach (EventLogEntry e in s.RecentEvents)
        {
            Console.WriteLine("  " + e);
        }
        Console.WriteLine("\n  SLA theo phân khúc:");
        foreach (SegmentSlaStatistics x in s.SlaStatistics)
        {
            Console.WriteLine($"    {x.DisplayName,-26} phục vụ {x.ServedCount,4}, vi phạm {x.ViolatedCount,4} ({x.ViolationRate:P1}), chờ TB {x.AverageWait:0.00}', lâu nhất {x.MaxWait:0.00}'");
        }
        Console.WriteLine(s.Warnings.Count == 0 ? "\n  Không có cảnh báo." : "\n  Cảnh báo:");
        foreach (string w in s.Warnings)
        {
            Console.WriteLine("    ! " + w);
        }
    }
}
