
using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace PensionPilot.IntegrationTests;

public class HealthEndpointTests
    : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public HealthEndpointTests(WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetHealth_ReturnsHealthyResponse()
    {
        // Arrange: Prepare the API request.
        var response = await _client.GetAsync("/api/health");

        // Assert: Verify the HTTP status.
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        // Assert: Verify the JSON response.
        var json = await response.Content.ReadAsStringAsync();

        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;

        Assert.Equal("Healthy", root.GetProperty("status").GetString());
        Assert.Equal("PensionPilot AI", root.GetProperty("application").GetString());
        Assert.Equal("1.0.0", root.GetProperty("version").GetString());
    }
}
