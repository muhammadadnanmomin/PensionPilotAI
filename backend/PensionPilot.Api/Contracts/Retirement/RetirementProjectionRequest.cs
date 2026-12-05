using System.ComponentModel.DataAnnotations;

namespace PensionPilot.Api.Contracts.Retirement;

public sealed class RetirementProjectionRequest : IValidatableObject
{
    [Range(0, 120)]
    public int CurrentAge { get; init; }

    [Range(1, 120)]
    public int RetirementAge { get; init; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal CurrentSavings { get; init; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal MonthlyContribution { get; init; }

    [Range(typeof(decimal), "-0.999999", "1")]
    public decimal ExpectedAnnualReturnRate { get; init; }

    [Range(typeof(decimal), "-0.999999", "1")]
    public decimal AnnualInflationRate { get; init; }

    public IEnumerable<ValidationResult> Validate(
        ValidationContext validationContext)
    {
        if (RetirementAge <= CurrentAge)
        {
            yield return new ValidationResult(
                "Retirement age must be greater than current age.",
                [nameof(RetirementAge)]);
        }
    }
}