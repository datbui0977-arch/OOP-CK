using BankQueueSimulation.Domain.Customers;
using BankQueueSimulation.Domain.Models;

namespace BankQueueSimulation.Application.Contracts;

/// <summary>
/// FACTORY (TV2 cài đặt): tạo khách theo cơ cấu phân khúc p_i của kịch bản.
/// BR-02: chỉ gắn phân khúc và ngưỡng SLA, không làm thay đổi tốc độ phục vụ μ.
/// </summary>
public interface ICustomerFactory
{
    Customer CreateCustomer(int sequenceId, double arrivalTime, ScenarioConfig scenario, Random rng);
}
