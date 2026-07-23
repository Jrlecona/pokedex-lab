using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Hosting;

namespace Pokedex.IntegrationTests;

/// <summary>
/// Verifies the environment-specific API documentation behavior.
/// </summary>
public sealed class ApiDocumentationTests
{
    /// <summary>
    /// Verifies that Swagger UI is available in Development and uses the built-in OpenAPI document.
    /// </summary>
    [Fact]
    public async Task GetSwaggerUi_InDevelopment_ReturnsSuccessAndReferencesOpenApiDocument()
    {
        await using var application = CreateApplication(Environments.Development);
        using var client = application.CreateClient();

        using var response = await client.GetAsync("/swagger");
        using var configurationResponse = await client.GetAsync("/swagger/index.js");
        var configurationContent = await configurationResponse.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(HttpStatusCode.OK, configurationResponse.StatusCode);
        Assert.Contains("/openapi/v1.json", configurationContent, StringComparison.Ordinal);
    }

    /// <summary>
    /// Verifies that the built-in OpenAPI document is available in Development.
    /// </summary>
    [Fact]
    public async Task GetOpenApiDocument_InDevelopment_ReturnsSuccess()
    {
        await using var application = CreateApplication(Environments.Development);
        using var client = application.CreateClient();

        using var response = await client.GetAsync("/openapi/v1.json");
        var content = await response.Content.ReadAsStringAsync();
        using var document = JsonDocument.Parse(content);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Pokedex API", document.RootElement.GetProperty("info").GetProperty("title").GetString());
        Assert.Equal("v1", document.RootElement.GetProperty("info").GetProperty("version").GetString());
    }

    /// <summary>
    /// Verifies that interactive and generated API documentation are unavailable in Production.
    /// </summary>
    /// <param name="path">The documentation path to request.</param>
    [Theory]
    [InlineData("/swagger/index.html")]
    [InlineData("/openapi/v1.json")]
    public async Task GetApiDocumentation_InProduction_ReturnsNotFound(string path)
    {
        await using var application = CreateApplication(Environments.Production);
        using var client = application.CreateClient();

        using var response = await client.GetAsync(path);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private static WebApplicationFactory<Program> CreateApplication(string environment)
    {
        return new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder => builder.UseEnvironment(environment));
    }
}
