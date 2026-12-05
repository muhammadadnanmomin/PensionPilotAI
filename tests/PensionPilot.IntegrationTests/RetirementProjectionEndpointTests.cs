
using System.Net;
using System.Net.Http.Json;
using PensionPilot.Api.Contracts.Retirement;
using Microsoft.AspNetCore.Mvc.Testing;

namespace PensionPilot.IntegrationTests.Retirement;

public class RetirementProjectionEndpointTests
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public RetirementProjectionEndpointTests(
        WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task CreateProjection_WithValidRequest_ReturnsExpectedProjection()
    {
        var request = new RetirementProjectionRequest
        {
            CurrentAge = 30,
            RetirementAge = 31,
            CurrentSavings = 100000m,
            MonthlyContribution = 5000m,
            ExpectedAnnualReturnRate = 0m,
            AnnualInflationRate = 0m
        };

        var response = await _client.PostAsJsonAsync(
            "/api/retirement/projection", request);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content
            .ReadFromJsonAsync<RetirementProjectionResponse>();

        Assert.NotNull(result);
        Assert.Equal(1, result.YearsUntilRetirement);
        Assert.Equal(12, result.MonthsUntilRetirement);
        Assert.Equal(160000m, result.ProjectedRetirementBalance);
        Assert.Equal(160000m, result.InflationAdjustedBalance);
        Assert.Equal(60000m, result.TotalAdditionalContributions);
        Assert.Equal(0m, result.EstimatedInvestmentGrowth);
    }

    [Fact]
    public async Task CreateProjection_WithInvalidRetirementAge_ReturnsBadRequest()
    {
        var request = new RetirementProjectionRequest
        {
            CurrentAge = 40,
            RetirementAge = 35,
            CurrentSavings = 100000m,
            MonthlyContribution = 5000m,
            ExpectedAnnualReturnRate = 0.05m,
            AnnualInflationRate = 0.03m
        };

        var response = await _client.PostAsJsonAsync(
            "/api/retirement/projection", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateProjection_WithNegativeSavings_ReturnsBadRequest()
    {
        var request = new RetirementProjectionRequest
        {
            CurrentAge = 30,
            RetirementAge = 60,
            CurrentSavings = -1000m,
            MonthlyContribution = 5000m,
            ExpectedAnnualReturnRate = 0.05m,
            AnnualInflationRate = 0.03m
        };

        var response = await _client.PostAsJsonAsync(
            "/api/retirement/projection", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateProjection_WithNegativeContribution_ReturnsBadRequest()
    {
        var request = new RetirementProjectionRequest
        {
            CurrentAge = 30,
            RetirementAge = 60,
            CurrentSavings = 100000m,
            MonthlyContribution = -500m,
            ExpectedAnnualReturnRate = 0.05m,
            AnnualInflationRate = 0.03m
        };

        var response = await _client.PostAsJsonAsync(
            "/api/retirement/projection", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateProjection_WithExcessiveReturnRate_ReturnsBadRequest()
    {
        var request = new RetirementProjectionRequest
        {
            CurrentAge = 30,
            RetirementAge = 60,
            CurrentSavings = 100000m,
            MonthlyContribution = 5000m,
            ExpectedAnnualReturnRate = 1.5m,
            AnnualInflationRate = 0.03m
        };

        var response = await _client.PostAsJsonAsync(
            "/api/retirement/projection", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task CreateProjection_WithExcessiveInflationRate_ReturnsBadRequest()
    {
        var request = new RetirementProjectionRequest
        {
            CurrentAge = 30,
            RetirementAge = 60,
            CurrentSavings = 100000m,
            MonthlyContribution = 5000m,
            ExpectedAnnualReturnRate = 0.05m,
            AnnualInflationRate = 1.5m
        };

        var response = await _client.PostAsJsonAsync(
            "/api/retirement/projection", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
