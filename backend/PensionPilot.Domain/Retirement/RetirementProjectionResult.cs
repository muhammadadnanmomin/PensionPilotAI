
namespace PensionPilot.Domain.Retirement;

/// <summary>
/// Contains the calculated retirement projection
/// and its inflation-adjusted value.
/// </summary>
public sealed record RetirementProjectionResult(
    int YearsUntilRetirement,
    int MonthsUntilRetirement,
    decimal ProjectedRetirementBalance,
    decimal InflationAdjustedBalance,
    decimal TotalAdditionalContributions,
    decimal EstimatedInvestmentGrowth
);
