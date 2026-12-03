
using PensionPilot.Domain.Retirement;

namespace PensionPilot.UnitTests.Retirement;

public class RetirementProjectionCalculatorTests
{
    private readonly RetirementProjectionCalculator _calculator = new();

    [Fact]
    public void Calculate_WithZeroReturn_CalculatesContributionsCorrectly()
    {
        var input = new RetirementProjectionInput(
            CurrentAge: 30,
            RetirementAge: 31,
            CurrentSavings: 100000m,
            MonthlyContribution: 5000m,
            ExpectedAnnualReturnRate: 0m,
            AnnualInflationRate: 0m
        );

        var result = _calculator.Calculate(input);

        Assert.Equal(12, result.MonthsUntilRetirement);
        Assert.Equal(160000m, result.ProjectedRetirementBalance);
        Assert.Equal(60000m, result.TotalAdditionalContributions);
        Assert.Equal(0m, result.EstimatedInvestmentGrowth);
    }

    [Fact]
    public void Calculate_WithInflation_AdjustsBalanceToTodaysValue()
    {
        var input = new RetirementProjectionInput(
            CurrentAge: 30,
            RetirementAge: 31,
            CurrentSavings: 100000m,
            MonthlyContribution: 5000m,
            ExpectedAnnualReturnRate: 0m,
            AnnualInflationRate: 0.05m
        );

        var result = _calculator.Calculate(input);

        Assert.Equal(152380.95m, result.InflationAdjustedBalance);
    }

    [Fact]
    public void Calculate_WithInvestmentReturn_ProducesInvestmentGrowth()
    {
        var input = new RetirementProjectionInput(
            CurrentAge: 30,
            RetirementAge: 31,
            CurrentSavings: 100000m,
            MonthlyContribution: 5000m,
            ExpectedAnnualReturnRate: 0.08m,
            AnnualInflationRate: 0m
        );

        var result = _calculator.Calculate(input);

        Assert.True(result.ProjectedRetirementBalance > 160000m);
        Assert.True(result.EstimatedInvestmentGrowth > 0m);
    }

    [Fact]
    public void Calculate_WithRetirementAgeEqualToCurrentAge_ThrowsException()
    {
        var input = new RetirementProjectionInput(
            CurrentAge: 30,
            RetirementAge: 30,
            CurrentSavings: 100000m,
            MonthlyContribution: 5000m,
            ExpectedAnnualReturnRate: 0.08m,
            AnnualInflationRate: 0.05m
        );

        Assert.Throws<ArgumentOutOfRangeException>(
            () => _calculator.Calculate(input));
    }

    [Fact]
    public void Calculate_WithNegativeSavings_ThrowsException()
    {
        var input = new RetirementProjectionInput(
            CurrentAge: 30,
            RetirementAge: 60,
            CurrentSavings: -1000m,
            MonthlyContribution: 5000m,
            ExpectedAnnualReturnRate: 0.08m,
            AnnualInflationRate: 0.05m
        );

        Assert.Throws<ArgumentOutOfRangeException>(
            () => _calculator.Calculate(input));
    }
}
