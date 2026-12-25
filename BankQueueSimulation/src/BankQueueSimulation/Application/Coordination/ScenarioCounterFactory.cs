using BankQueueSimulation.Application.Contracts;
using BankQueueSimulation.Domain.Counters;
using BankQueueSimulation.Domain.Models;

namespace BankQueueSimulation.Application.Coordination;

/// <summary>
/// ConcreteCreator: tạo c quầy theo thứ tự các loại quầy trong kịch bản, đánh số 1..c,
/// mã quầy = tiền tố của loại + số thứ tự (GDV-01, HT-05...).
/// </summary>
public sealed class ScenarioCounterFactory : ICounterFactory
{
    public IReadOnlyList<ServiceCounter> CreateCounters(ScenarioConfig scenario)
    {
        ArgumentNullException.ThrowIfNull(scenario);
        var counters = new List<ServiceCounter>(scenario.CounterCount);
        int number = 1;
        foreach (CounterType type in scenario.CounterTypes)
        {
            for (int i = 0; i < type.Count; i++)
            {
                counters.Add(new ServiceCounter(number, $"{type.CodePrefix}-{number:D2}", type));
                number++;
            }
        }
        return counters;
    }
}
