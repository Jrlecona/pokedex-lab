using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Pokedex.Application.Pokemon;

namespace Pokedex.IntegrationTests;

/// <summary>Verifies the public Pokémon details endpoint through the in-process host.</summary>
public sealed class PokemonDetailsEndpointTests
{
    /// <summary>Verifies name and numeric lookups return the stable details contract.</summary>
    [Theory]
    [InlineData("pikachu", "pikachu")]
    [InlineData("PIKACHU", "pikachu")]
    [InlineData("25", "25")]
    public async Task GetPokemonDetails_WithValidLookup_ReturnsDetails(
        string routeValue,
        string expectedLookup)
    {
        var fake = new DetailsPokeApiClient();
        await using var application = CreateApplication(fake);
        using var client = application.CreateClient();

        using var response = await client.GetAsync($"/api/pokemon/{routeValue}");
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var result = document.RootElement;

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(expectedLookup, fake.Identifier);
        Assert.Equal(25, result.GetProperty("id").GetInt32());
        Assert.Equal("Pikachu", result.GetProperty("displayName").GetString());
        Assert.Equal(0.4m, result.GetProperty("height").GetProperty("metres").GetDecimal());
        Assert.Equal(6m, result.GetProperty("weight").GetProperty("kilograms").GetDecimal());
        Assert.Equal("electric", result.GetProperty("types")[0].GetProperty("name").GetString());
        Assert.True(result.GetProperty("abilities")[1].GetProperty("isHidden").GetBoolean());
        Assert.Equal(90, result.GetProperty("stats").GetProperty("speed").GetInt32());
    }

    /// <summary>Verifies malformed route identifiers return 400 Problem Details.</summary>
    [Theory]
    [InlineData("/api/pokemon/0")]
    [InlineData("/api/pokemon/-1")]
    [InlineData("/api/pokemon/bad_value")]
    public async Task GetPokemonDetails_WithInvalidIdentifier_ReturnsBadRequest(string path)
    {
        await using var application = CreateApplication(new DetailsPokeApiClient());
        using var client = application.CreateClient();

        using var response = await client.GetAsync(path);
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(400, document.RootElement.GetProperty("status").GetInt32());
        Assert.False(string.IsNullOrWhiteSpace(
            document.RootElement.GetProperty("traceId").GetString()));
    }

    /// <summary>Verifies a missing Pokémon returns safe 404 Problem Details.</summary>
    [Fact]
    public async Task GetPokemonDetails_WhenMissing_ReturnsNotFound()
    {
        await using var application = CreateApplication(new DetailsPokeApiClient(returnMissing: true));
        using var client = application.CreateClient();

        using var response = await client.GetAsync("/api/pokemon/missing");
        var content = await response.Content.ReadAsStringAsync();
        using var document = JsonDocument.Parse(content);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal("Pokémon not found.", document.RootElement.GetProperty("title").GetString());
        Assert.DoesNotContain("PokéAPI", content, StringComparison.Ordinal);
    }

    /// <summary>Verifies upstream details failures use existing safe 502 behavior.</summary>
    [Fact]
    public async Task GetPokemonDetails_WhenUpstreamFails_ReturnsSafeBadGateway()
    {
        await using var application = CreateApplication(
            new DetailsPokeApiClient(new ExternalServiceException("Sensitive upstream details.")));
        using var client = application.CreateClient();

        using var response = await client.GetAsync("/api/pokemon/pikachu");
        var content = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.BadGateway, response.StatusCode);
        Assert.DoesNotContain("Sensitive upstream details.", content, StringComparison.Ordinal);
    }

    /// <summary>Verifies the existing list endpoint remains successful with details registered.</summary>
    [Fact]
    public async Task GetPokemonList_AfterDetailsRegistration_RemainsSuccessful()
    {
        await using var application = CreateApplication(new DetailsPokeApiClient());
        using var client = application.CreateClient();

        using var response = await client.GetAsync("/api/pokemon?page=1&pageSize=20");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private static WebApplicationFactory<Program> CreateApplication(DetailsPokeApiClient fake)
    {
        return new WebApplicationFactory<Program>()
            .WithWebHostBuilder(builder =>
            {
                builder.UseEnvironment("Development");
                builder.ConfigureServices(services =>
                {
                    services.RemoveAll<IPokeApiClient>();
                    services.AddSingleton<IPokeApiClient>(fake);
                });
            });
    }

    private sealed class DetailsPokeApiClient : IPokeApiClient
    {
        private readonly Exception? _exception;
        private readonly bool _returnMissing;

        public DetailsPokeApiClient(Exception? exception = null, bool returnMissing = false)
        {
            _exception = exception;
            _returnMissing = returnMissing;
        }

        public string? Identifier { get; private set; }

        public Task<PokemonDetailsSource?> GetPokemonDetailsAsync(
            string normalizedNameOrId,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (_exception is not null)
            {
                throw _exception;
            }

            Identifier = normalizedNameOrId;
            if (_returnMissing)
            {
                return Task.FromResult<PokemonDetailsSource?>(null);
            }

            return Task.FromResult<PokemonDetailsSource?>(CreateDetails());
        }

        public Task<PokemonSourcePage> GetPokemonAsync(
            int offset,
            int limit,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(new PokemonSourcePage(
                1,
                [new PokemonSourceResource("pikachu", "https://example.test/pokemon/25/")]));
        }

        public Task<IReadOnlyList<PokemonSourceResource>> GetAllPokemonResourcesAsync(
            CancellationToken cancellationToken)
        {
            throw new NotSupportedException();
        }

        private static PokemonDetailsSource CreateDetails()
        {
            return new PokemonDetailsSource(
                25,
                "pikachu",
                4,
                60,
                [new PokemonTypeSource("electric", 1)],
                [
                    new PokemonAbilitySource("static", 1, false),
                    new PokemonAbilitySource("lightning-rod", 3, true),
                ],
                [
                    new PokemonStatSource("speed", 90),
                    new PokemonStatSource("hp", 35),
                    new PokemonStatSource("attack", 55),
                    new PokemonStatSource("defense", 40),
                    new PokemonStatSource("special-defense", 50),
                    new PokemonStatSource("special-attack", 50),
                ]);
        }
    }
}
