using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace Pokedex.IntegrationTests;

/// <summary>
/// Verifies centralized exception handling and Problem Details responses.
/// </summary>
public sealed class ProblemDetailsTests
{
    /// <summary>
    /// Verifies that an unhandled exception becomes a safe RFC 7807 response.
    /// </summary>
    [Fact]
    public async Task GetUnhandledFailure_ReturnsSafeProblemDetails()
    {
        await using var application = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment(Environments.Production);
                builder.ConfigureServices(services =>
                {
                    services
                        .AddControllers()
                        .AddApplicationPart(typeof(TestExceptionController).Assembly);
                });
            });
        using var client = application.CreateClient();

        using var response = await client.GetAsync("/__tests/failure");
        var content = await response.Content.ReadAsStringAsync();
        using var document = JsonDocument.Parse(content);
        var problem = document.RootElement;

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(500, problem.GetProperty("status").GetInt32());
        Assert.Equal("An unexpected error occurred.", problem.GetProperty("title").GetString());
        Assert.Equal("/__tests/failure", problem.GetProperty("instance").GetString());
        Assert.False(string.IsNullOrWhiteSpace(problem.GetProperty("traceId").GetString()));
        Assert.DoesNotContain("Sensitive integration-test exception.", content, StringComparison.Ordinal);
    }
}
