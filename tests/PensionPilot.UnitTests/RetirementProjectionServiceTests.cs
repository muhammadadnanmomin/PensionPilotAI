using PensionPilot.Application.Retirement;
using PensionPilot.Domain.Retirement;

namespace PensionPilot.UnitTests.Retirement;

public class RetirementProjectionServiceTests
{
    private readonly RetirementProjectionService _service;

    public RetirementProjectionServiceTests()
    {
        var calculator = new RetirementProjectionCalculator();
        _service = new RetirementProjectionService(calculator);
    }

    [Fact]
    public void Calculate_WithValidInput_ReturnsProjectionResult()
    {
        // Arrange
        var input = new RetirementProjectionInput(
            CurrentAge: 30,
            RetirementAge: 31,
            CurrentSavings: 100000m,
            MonthlyContribution: 5000m,
            ExpectedAnnualReturnRate: 0m,
            AnnualInflationRate: 0m
        );

        // Act
        var result = _service.Calculate(input);

        // Assert
        Assert.Equal(12, result.MonthsUntilRetirement);
        Assert.Equal(160000m, result.ProjectedRetirementBalance);
        Assert.Equal(60000m, result.TotalAdditionalContributions);
    }

    [Fact]
    public void Calculate_WithInvalidInput_PropagatesValidationException()
    {
        // Arrange
        var input = new RetirementProjectionInput(
            CurrentAge: 40,
            RetirementAge: 35,
            CurrentSavings: 100000m,
            MonthlyContribution: 5000m,
            ExpectedAnnualReturnRate: 0m,
            AnnualInflationRate: 0m
        );

        // Act & Assert
        Assert.Throws<ArgumentOutOfRangeException>(
            () => _service.Calculate(input));
    }
}