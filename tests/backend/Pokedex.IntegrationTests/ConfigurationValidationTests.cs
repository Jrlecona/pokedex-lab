using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Options;

namespace Pokedex.IntegrationTests;

/// <summary>
/// Verifies startup validation for required platform configuration.
/// </summary>
public sealed class ConfigurationValidationTests
{
    /// <summary>
    /// Verifies that invalid PokéAPI configuration prevents application startup.
    /// </summary>
    /// <param name="key">The configuration key to override.</param>
    /// <param name="value">The invalid configuration value.</param>
    /// <param name="expectedMessage">The validation message fragment.</param>
    [Theory]
    [InlineData("PokeApi:BaseUrl", "not-an-absolute-uri", "PokeApi:BaseUrl")]
    [InlineData("PokeApi:TimeoutSeconds", "0", "PokeApi:TimeoutSeconds")]
    public void CreateClient_WithInvalidPokeApiOptions_ThrowsOptionsValidationException(
        string key,
        string value,
        string expectedMessage)
    {
        using var application = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.ConfigureAppConfiguration((_, configuration) =>
                {
                    configuration.AddInMemoryCollection(new Dictionary<string, string?>
                    {
                        [key] = value,
                    });
                });
            });

        var exception = Assert.Throws<OptionsValidationException>(() => application.CreateClient());

        Assert.Contains(expectedMessage, exception.Message, StringComparison.Ordinal);
    }
}
