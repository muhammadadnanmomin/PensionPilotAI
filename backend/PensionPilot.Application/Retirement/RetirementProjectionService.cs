
using PensionPilot.Domain.Retirement;

namespace PensionPilot.Application.Retirement;

/// <summary>
/// Coordinates retirement projection operations
/// by delegating calculations to the Domain layer.
/// </summary>
public sealed class RetirementProjectionService
    : IRetirementProjectionService
{
    private readonly RetirementProjectionCalculator _calculator;

    public RetirementProjectionService(
        RetirementProjectionCalculator calculator)
    {
        _calculator = calculator;
    }

    public RetirementProjectionResult Calculate(
        RetirementProjectionInput input)
    {
        return _calculator.Calculate(input);
    }
}
