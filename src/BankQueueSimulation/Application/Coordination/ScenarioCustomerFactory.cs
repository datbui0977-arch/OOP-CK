using BankQueueSimulation.Application.Contracts;
using BankQueueSimulation.Domain.Customers;
using BankQueueSimulation.Domain.Models;

namespace BankQueueSimulation.Application.Coordination;

/// <summary>
/// ConcreteCreator: chọn phân khúc cho khách mới bằng "bánh xe quay" theo tỷ lệ p_i.
/// Không lưu trạng thái: kịch bản và bộ sinh số ngẫu nhiên đến theo từng lời gọi.
/// </summary>
public sealed class ScenarioCustomerFactory : ICustomerFactory
{
    public Customer CreateCustomer(int sequenceId, double arrivalTime, ScenarioConfig scenario, Random rng)
    {
        ArgumentNullException.ThrowIfNull(scenario);
        ArgumentNullException.ThrowIfNull(rng);
        if (scenario.Segments.Count == 0)
        {
            throw new InvalidOperationException("Kịch bản không có phân khúc khách");
        }

        double u = rng.NextDouble();
        double cumulative = 0.0;
        foreach (CustomerSegment segment in scenario.Segments)
        {
            cumulative += segment.Proportion;
            if (u < cumulative)
            {
                return new Customer(sequenceId, arrivalTime, segment);
            }
        }
        // Sai số làm tròn khiến tổng tỷ lệ nhỉnh dưới 1: rơi vào phân khúc cuối.
        return new Customer(sequenceId, arrivalTime, scenario.Segments[^1]);
    }
}
