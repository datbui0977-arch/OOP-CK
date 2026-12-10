using BankQueueSimulation.Application.Contracts;
using BankQueueSimulation.Domain.Customers;
using BankQueueSimulation.Domain.Events;
using BankQueueSimulation.Domain.Models;

namespace BankQueueSimulation.Application.Coordination;

/// <summary>ConcreteObserver: ghi nhật ký từng sự kiện của phiên gần nhất (UC-07).</summary>
public sealed class EventLogObserver : ISimulationObserver
{
    private readonly List<EventLogEntry> _entries = new();

    public IReadOnlyList<EventLogEntry> Entries => _entries;

    public void OnSimulationStarted(ScenarioConfig scenario, int seed) => _entries.Clear();

    public void OnEventProcessed(DiscreteEvent processedEvent, int queueLength, int busyCounters)
    {
        _entries.Add(new EventLogEntry(processedEvent.Time, processedEvent.Kind, processedEvent.Describe(),
            queueLength, busyCounters));
    }

    public void OnServiceStarted(Customer customer, string counterCode, double waitMinutes, double now)
    {
    }

    public void OnSimulationCompleted(SimulationMetrics metrics)
    {
    }
}
