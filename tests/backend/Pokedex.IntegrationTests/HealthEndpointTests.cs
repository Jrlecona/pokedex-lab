using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Pokedex.IntegrationTests;

/// <summary>
/// Verifies the API health-check endpoint through the in-process test host.
/// </summary>
public sealed class HealthEndpointTests
{
    /// <summary>
    /// Verifies that the API starts and reports a healthy response.
    /// </summary>
    [Fact]
    public async Task GetHealth_ReturnsSuccess()
    {
        await using var application = new WebApplicationFactory<Program>();
        using var client = application.CreateClient();

        using var response = await client.GetAsync("/health");
        var content = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("text/plain", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("Healthy", content);
    }
}
