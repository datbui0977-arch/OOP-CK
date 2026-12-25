using System.Text.Json;
using BankQueueSimulation.Application.Contracts;
using BankQueueSimulation.Domain.Counters;
using BankQueueSimulation.Domain.Customers;
using BankQueueSimulation.Domain.Exceptions;
using BankQueueSimulation.Domain.Models;

namespace BankQueueSimulation.Persistence;

/// <summary>Đọc kịch bản từ file JSON trong config/scenarios (đường dẫn tương đối với file thực thi).</summary>
public sealed class JsonConfigRepository : IConfigRepository
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNameCaseInsensitive = true,
        ReadCommentHandling = JsonCommentHandling.Skip,
        AllowTrailingCommas = true,
    };

    private readonly AppPaths _paths;

    public JsonConfigRepository(AppPaths paths)
    {
        _paths = paths ?? throw new ArgumentNullException(nameof(paths));
    }

    public IReadOnlyList<string> ListAvailableScenarios()
    {
        string dir = _paths.ScenariosDirectory;
        if (!Directory.Exists(dir))
        {
            return Array.Empty<string>();
        }
        return Directory.GetFiles(dir, "*.json")
            .Select(f => Path.GetFileName(f))
            .OrderBy(n => n, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    public ScenarioConfig LoadScenario(string fileName)
    {
        if (string.IsNullOrWhiteSpace(fileName) || fileName != Path.GetFileName(fileName))
        {
            throw new InvalidScenarioConfigException($"Tên file kịch bản không hợp lệ: \"{fileName}\"");
        }
        string path = Path.Combine(_paths.ScenariosDirectory, fileName);
        if (!File.Exists(path))
        {
            throw new InvalidScenarioConfigException($"Không tìm thấy kịch bản {Path.Combine("config", "scenarios", fileName)}");
        }

        ScenarioConfigDto? dto;
        try
        {
            dto = JsonSerializer.Deserialize<ScenarioConfigDto>(File.ReadAllText(path), Options);
        }
        catch (JsonException ex)
        {
            throw new InvalidScenarioConfigException($"File {fileName} sai cú pháp JSON: {ex.Message}", ex);
        }
        if (dto is null)
        {
            throw new InvalidScenarioConfigException($"File {fileName} rỗng");
        }
        return ToDomain(dto);
    }

    private static ScenarioConfig ToDomain(ScenarioConfigDto dto)
    {
        var segments = dto.Segments
            .Select(s => new CustomerSegment(s.Code, s.DisplayName, s.Proportion, s.SlaMaxWaitMinutes))
            .ToList();
        var counterTypes = dto.CounterTypes
            .Select(t => new CounterType(t.Code, t.DisplayName, t.Count, t.WarnThreshold, t.CodePrefix))
            .ToList();
        return new ScenarioConfig(dto.Name, dto.ArrivalRate, dto.ServiceRate, dto.CounterCount, dto.DurationMinutes,
            segments, counterTypes, dto.TargetMaxWaitMinutes, dto.Replications, dto.BaseSeed);
    }
}
