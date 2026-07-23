using System.Net;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Pokedex.Application.Pokemon;

namespace Pokedex.IntegrationTests;

/// <summary>Verifies the public Pokémon search endpoint through the in-process host.</summary>
public sealed class PokemonSearchEndpointTests
{
    /// <summary>Verifies partial search, case normalization, ranking, and pagination metadata.</summary>
    [Theory]
    [InlineData("char")]
    [InlineData("CHAR")]
    public async Task Search_WithPartialName_ReturnsRankedMatches(string query)
    {
        await using var application = CreateApplication(new SearchPokeApiClient());
        using var client = application.CreateClient();

        using var response = await client.GetAsync(
            $"/api/pokemon/search?query={query}&page=1&pageSize=2");
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var result = document.RootElement;

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(3, result.GetProperty("totalCount").GetInt32());
        Assert.Equal(2, result.GetProperty("totalPages").GetInt32());
        Assert.Equal("charmander", result.GetProperty("items")[0].GetProperty("name").GetString());
        Assert.Equal("charmeleon", result.GetProperty("items")[1].GetProperty("name").GetString());
    }

    /// <summary>Verifies numeric search uses exact ID matching.</summary>
    [Fact]
    public async Task Search_WithNumericId_ReturnsExactPokemon()
    {
        await using var application = CreateApplication(new SearchPokeApiClient());
        using var client = application.CreateClient();

        using var response = await client.GetAsync("/api/pokemon/search?query=25");
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(25, document.RootElement.GetProperty("items")[0].GetProperty("id").GetInt32());
    }

    /// <summary>Verifies missing, empty, whitespace, and invalid pagination use 400 Problem Details.</summary>
    [Theory]
    [InlineData("/api/pokemon/search")]
    [InlineData("/api/pokemon/search?query=")]
    [InlineData("/api/pokemon/search?query=%20%20")]
    [InlineData("/api/pokemon/search?query=-1")]
    [InlineData("/api/pokemon/search?query=pika&page=0")]
    [InlineData("/api/pokemon/search?query=pika&pageSize=0")]
    [InlineData("/api/pokemon/search?query=pika&pageSize=101")]
    public async Task Search_WithInvalidInput_ReturnsProblemDetails(string path)
    {
        await using var application = CreateApplication(new SearchPokeApiClient());
        using var client = application.CreateClient();

        using var response = await client.GetAsync(path);
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(400, document.RootElement.GetProperty("status").GetInt32());
        Assert.False(string.IsNullOrWhiteSpace(
            document.RootElement.GetProperty("traceId").GetString()));
    }

    /// <summary>Verifies no matches return a successful empty result.</summary>
    [Fact]
    public async Task Search_WithNoMatches_ReturnsEmptySuccess()
    {
        await using var application = CreateApplication(new SearchPokeApiClient());
        using var client = application.CreateClient();

        using var response = await client.GetAsync("/api/pokemon/search?query=zzzz");
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var result = document.RootElement;

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(0, result.GetProperty("totalCount").GetInt32());
        Assert.Equal(0, result.GetProperty("totalPages").GetInt32());
        Assert.Empty(result.GetProperty("items").EnumerateArray());
    }

    /// <summary>Verifies upstream index failures use existing safe Problem Details.</summary>
    [Fact]
    public async Task Search_WhenIndexLoadFails_ReturnsSafeBadGateway()
    {
        await using var application = CreateApplication(
            new SearchPokeApiClient(new ExternalServiceException("Sensitive search failure.")));
        using var client = application.CreateClient();

        using var response = await client.GetAsync("/api/pokemon/search?query=pika");
        var content = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.BadGateway, response.StatusCode);
        Assert.DoesNotContain("Sensitive search failure.", content, StringComparison.Ordinal);
    }

    /// <summary>Verifies existing list and details routes remain distinct and successful.</summary>
    [Theory]
    [InlineData("/api/pokemon")]
    [InlineData("/api/pokemon/pikachu")]
    public async Task ExistingPokemonRoutes_AfterSearchRegistration_RemainSuccessful(string path)
    {
        await using var application = CreateApplication(new SearchPokeApiClient());
        using var client = application.CreateClient();

        using var response = await client.GetAsync(path);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private static WebApplicationFactory<Program> CreateApplication(SearchPokeApiClient fake)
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

    private sealed class SearchPokeApiClient : IPokeApiClient
    {
        private static readonly PokemonSourceResource[] Resources =
        [
            Resource(6, "charizard"),
            Resource(5, "charmeleon"),
            Resource(4, "charmander"),
            Resource(25, "pikachu"),
        ];
        private readonly Exception? _exception;

        public SearchPokeApiClient(Exception? exception = null)
        {
            _exception = exception;
        }

        public Task<IReadOnlyList<PokemonSourceResource>> GetAllPokemonResourcesAsync(
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (_exception is not null)
            {
                throw _exception;
            }

            return Task.FromResult<IReadOnlyList<PokemonSourceResource>>(Resources);
        }

        public Task<PokemonSourcePage> GetPokemonAsync(
            int offset,
            int limit,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(new PokemonSourcePage(Resources.Length, Resources));
        }

        public Task<PokemonDetailsSource?> GetPokemonDetailsAsync(
            string normalizedNameOrId,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult<PokemonDetailsSource?>(new PokemonDetailsSource(
                25,
                "pikachu",
                4,
                60,
                [new PokemonTypeSource("electric", 1)],
                [new PokemonAbilitySource("static", 1, false)],
                [
                    new PokemonStatSource("hp", 35),
                    new PokemonStatSource("attack", 55),
                    new PokemonStatSource("defense", 40),
                    new PokemonStatSource("special-attack", 50),
                    new PokemonStatSource("special-defense", 50),
                    new PokemonStatSource("speed", 90),
                ]));
        }

        private static PokemonSourceResource Resource(int id, string name)
        {
            return new PokemonSourceResource(name, $"https://example.test/pokemon/{id}/");
        }
    }
}
