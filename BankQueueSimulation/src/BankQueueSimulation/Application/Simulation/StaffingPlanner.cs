using BankQueueSimulation.Domain.Exceptions;
using BankQueueSimulation.Domain.Models;

namespace BankQueueSimulation.Application.Simulation;

/// <summary>
/// UC-03: tìm số quầy nhỏ nhất c_min để W_q(c) ≤ X. Bắt đầu từ ⌊λ/μ⌋ + 1 (số quầy nhỏ nhất cho ρ &lt; 1)
/// và tăng dần, vì W_q giảm khi c tăng.
/// </summary>
public sealed class StaffingPlanner
{
    private const int MaxCounters = 200;
    private readonly ErlangCCalculator _calculator;

    public StaffingPlanner(ErlangCCalculator calculator)
    {
        _calculator = calculator ?? throw new ArgumentNullException(nameof(calculator));
    }

    public StaffingRecommendation FindMinimumCounters(double arrivalRate, double serviceRate, double targetMaxWait)
    {
        if (!(arrivalRate > 0) || !(serviceRate > 0) || !(targetMaxWait > 0))
        {
            throw new InvalidQueueingParameterException("λ, μ và X phải > 0");
        }

        int start = (int)Math.Floor(arrivalRate / serviceRate) + 1;
        int? minimum = null;
        for (int c = start; c <= MaxCounters; c++)
        {
            if (_calculator.Compute(arrivalRate, serviceRate, c).Wq <= targetMaxWait)
            {
                minimum = c;
                break;
            }
        }
        if (minimum is null)
        {
            throw new InvalidQueueingParameterException($"Không tìm được c ≤ {MaxCounters} đáp ứng W_q ≤ {targetMaxWait}");
        }

        var options = new List<StaffingOption>();
        for (int c = start; c <= minimum.Value + 2; c++)
        {
            var result = _calculator.Compute(arrivalRate, serviceRate, c);
            options.Add(new StaffingOption(c, result.Rho, result.Wq, result.Wq <= targetMaxWait));
        }
        return new StaffingRecommendation(minimum.Value, targetMaxWait, options, null);
    }
}
