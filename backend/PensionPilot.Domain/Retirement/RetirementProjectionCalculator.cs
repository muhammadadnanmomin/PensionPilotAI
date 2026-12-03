
namespace PensionPilot.Domain.Retirement;

/// <summary>
/// Calculates the future value of retirement savings
/// using monthly contributions and monthly compounding.
/// </summary>
public sealed class RetirementProjectionCalculator
{
    public RetirementProjectionResult Calculate(
        RetirementProjectionInput input)
    {
        ArgumentNullException.ThrowIfNull(input);

        Validate(input);

        int yearsUntilRetirement =
            input.RetirementAge - input.CurrentAge;

        int monthsUntilRetirement =
            yearsUntilRetirement * 12;

        // Convert effective annual return into an effective monthly rate.
        decimal monthlyReturnRate = ConvertAnnualRateToMonthly(
            input.ExpectedAnnualReturnRate);

        // Calculate how much the existing savings will grow.
        decimal balance = input.CurrentSavings;

        // Contributions are added at the end of each month.
        for (int month = 0; month < monthsUntilRetirement; month++)
        {
            balance = balance * (1 + monthlyReturnRate)
                      + input.MonthlyContribution;
        }

        decimal totalAdditionalContributions =
            input.MonthlyContribution * monthsUntilRetirement;

        decimal investmentGrowth =
            balance
            - input.CurrentSavings
            - totalAdditionalContributions;

        // Convert the future balance into today's purchasing power.
        double inflationFactor = Math.Pow(
            (double)(1 + input.AnnualInflationRate),
            yearsUntilRetirement);

        decimal inflationAdjustedBalance =
            balance / (decimal)inflationFactor;

        return new RetirementProjectionResult(
            YearsUntilRetirement: yearsUntilRetirement,
            MonthsUntilRetirement: monthsUntilRetirement,
            ProjectedRetirementBalance: RoundMoney(balance),
            InflationAdjustedBalance: RoundMoney(inflationAdjustedBalance),
            TotalAdditionalContributions: RoundMoney(totalAdditionalContributions),
            EstimatedInvestmentGrowth: RoundMoney(investmentGrowth)
        );
    }

    private static decimal ConvertAnnualRateToMonthly(decimal annualRate)
    {
        double monthlyRate = Math.Pow(
            (double)(1 + annualRate),
            1.0 / 12.0) - 1.0;

        return (decimal)monthlyRate;
    }

    private static decimal RoundMoney(decimal amount)
    {
        return Math.Round(amount, 2, MidpointRounding.AwayFromZero);
    }

    private static void Validate(RetirementProjectionInput input)
    {
        if (input.CurrentAge < 0 || input.CurrentAge > 120)
            throw new ArgumentOutOfRangeException(
                nameof(input.CurrentAge),
                "Current age must be between 0 and 120.");

        if (input.RetirementAge <= input.CurrentAge ||
            input.RetirementAge > 120)
            throw new ArgumentOutOfRangeException(
                nameof(input.RetirementAge),
                "Retirement age must be greater than current age and at most 120.");

        if (input.CurrentSavings < 0)
            throw new ArgumentOutOfRangeException(
                nameof(input.CurrentSavings),
                "Current savings cannot be negative.");

        if (input.MonthlyContribution < 0)
            throw new ArgumentOutOfRangeException(
                nameof(input.MonthlyContribution),
                "Monthly contribution cannot be negative.");

        if (input.ExpectedAnnualReturnRate <= -1 ||
            input.ExpectedAnnualReturnRate > 1)
            throw new ArgumentOutOfRangeException(
                nameof(input.ExpectedAnnualReturnRate),
                "Annual return must be greater than -100% and no more than 100%.");

        if (input.AnnualInflationRate <= -1 ||
            input.AnnualInflationRate > 1)
            throw new ArgumentOutOfRangeException(
                nameof(input.AnnualInflationRate),
                "Annual inflation must be greater than -100% and no more than 100%.");
    }
}
