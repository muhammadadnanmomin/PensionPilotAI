using Microsoft.AspNetCore.Mvc;
using PensionPilot.Api.Contracts.Retirement;
using PensionPilot.Application.Retirement;
using PensionPilot.Domain.Retirement;

namespace PensionPilot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RetirementController : ControllerBase
{
    private readonly IRetirementProjectionService _service;

    public RetirementController(
        IRetirementProjectionService service)
    {
        _service = service;
    }

    [HttpPost("projection")]
    public ActionResult<RetirementProjectionResponse> CreateProjection(
        [FromBody] RetirementProjectionRequest request)
    {
        // Convert the API request into Domain input.
        var input = new RetirementProjectionInput(
            request.CurrentAge,
            request.RetirementAge,
            request.CurrentSavings,
            request.MonthlyContribution,
            request.ExpectedAnnualReturnRate,
            request.AnnualInflationRate
        );

        // Ask the Application layer to perform the use case.
        var result = _service.Calculate(input);

        // Convert the Domain result into an API response.
        var response = new RetirementProjectionResponse(
            result.YearsUntilRetirement,
            result.MonthsUntilRetirement,
            result.ProjectedRetirementBalance,
            result.InflationAdjustedBalance,
            result.TotalAdditionalContributions,
            result.EstimatedInvestmentGrowth
        );

        return Ok(response);
    }
}