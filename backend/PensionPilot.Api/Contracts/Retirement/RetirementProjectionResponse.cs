namespace PensionPilot.Api.Contracts.Retirement;

/// <summary>
/// Represents the retirement projection returned by the API.
/// </summary>
public sealed record RetirementProjectionResponse(
    int YearsUntilRetirement,
    int MonthsUntilRetirement,
    decimal ProjectedRetirementBalance,
    decimal InflationAdjustedBalance,
    decimal TotalAdditionalContributions,
    decimal EstimatedInvestmentGrowth
);