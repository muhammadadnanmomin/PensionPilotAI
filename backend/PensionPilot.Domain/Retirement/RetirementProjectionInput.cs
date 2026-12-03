
namespace PensionPilot.Domain.Retirement;

/// <summary>
/// Contains the assumptions and financial information
/// required to calculate a retirement projection.
/// </summary>
public sealed record RetirementProjectionInput(
    int CurrentAge,
    int RetirementAge,
    decimal CurrentSavings,
    decimal MonthlyContribution,
    decimal ExpectedAnnualReturnRate,
    decimal AnnualInflationRate
);
