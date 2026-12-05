
using PensionPilot.Domain.Retirement;

namespace PensionPilot.Application.Retirement;

/// <summary>
/// Defines the application operation for calculating
/// a retirement projection.
/// </summary>
public interface IRetirementProjectionService
{
    RetirementProjectionResult Calculate(
        RetirementProjectionInput input);
}
