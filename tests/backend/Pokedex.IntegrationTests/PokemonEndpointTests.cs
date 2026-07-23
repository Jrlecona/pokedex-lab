using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Pokedex.Application.Pokemon;

namespace Pokedex.IntegrationTests;

/// <summary>Verifies the public Pokémon list endpoint through the in-process host.</summary>
public sealed class PokemonEndpointTests
{
    /// <summary>Verifies defaults and the stable public contract.</summary>
    [Fact]
    public async Task GetPokemon_WithDefaults_ReturnsFirstPage()
    {
        var fake = new FakePokeApiClient();
        await using var application = CreateApplication(fake);
        using var client = application.CreateClient();

        using var response = await client.GetAsync("/api/pokemon");
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        var result = document.RootElement;

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(1, result.GetProperty("page").GetInt32());
        Assert.Equal(20, result.GetProperty("pageSize").GetInt32());
        Assert.Equal(21, result.GetProperty("totalCount").GetInt32());
        Assert.Equal(2, result.GetProperty("totalPages").GetInt32());
        var item = result.GetProperty("items")[0];
        Assert.Equal(1, item.GetProperty("id").GetInt32());
        Assert.Equal("bulbasaur", item.GetProperty("name").GetString());
        Assert.Equal("Bulbasaur", item.GetProperty("displayName").GetString());
        Assert.EndsWith("/1.png", item.GetProperty("imageUrl").GetString(), StringComparison.Ordinal);
        Assert.Equal(0, fake.Offset);
        Assert.Equal(20, fake.Limit);
    }

    /// <summary>Verifies query pagination maps to offset pagination.</summary>
    [Fact]
    public async Task GetPokemon_WithSecondPage_MapsPagination()
    {
        var fake = new FakePokeApiClient();
        await using var application = CreateApplication(fake);
        using var client = application.CreateClient();

        using var response = await client.GetAsync("/api/pokemon?page=2&pageSize=10");
        var result = await response.Content.ReadFromJsonAsync<JsonElement>();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(2, result.GetProperty("page").GetInt32());
        Assert.Equal(10, result.GetProperty("pageSize").GetInt32());
        Assert.Equal(10, fake.Offset);
        Assert.Equal(10, fake.Limit);
    }

    /// <summary>Verifies invalid pagination uses validation Problem Details.</summary>
    [Theory]
    [InlineData("/api/pokemon?page=0")]
    [InlineData("/api/pokemon?pageSize=0")]
    [InlineData("/api/pokemon?pageSize=101")]
    public async Task GetPokemon_WithInvalidPagination_ReturnsProblemDetails(string path)
    {
        await using var application = CreateApplication(new FakePokeApiClient());
        using var client = application.CreateClient();

        using var response = await client.GetAsync(path);
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(400, document.RootElement.GetProperty("status").GetInt32());
        Assert.False(string.IsNullOrWhiteSpace(
            document.RootElement.GetProperty("traceId").GetString()));
    }

    /// <summary>Verifies upstream failures become safe 502 Problem Details.</summary>
    [Fact]
    public async Task GetPokemon_WhenUpstreamFails_ReturnsSafeBadGateway()
    {
        await using var application = CreateApplication(
            new FakePokeApiClient(new ExternalServiceException("Sensitive upstream body.")));
        using var client = application.CreateClient();

        using var response = await client.GetAsync("/api/pokemon");
        var content = await response.Content.ReadAsStringAsync();
        using var document = JsonDocument.Parse(content);

        Assert.Equal(HttpStatusCode.BadGateway, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal(502, document.RootElement.GetProperty("status").GetInt32());
        Assert.DoesNotContain("Sensitive upstream body.", content, StringComparison.Ordinal);
    }

    private static WebApplicationFactory<Program> CreateApplication(FakePokeApiClient fake)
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

    private sealed class FakePokeApiClient : IPokeApiClient
    {
        private readonly Exception? _exception;

        public FakePokeApiClient(Exception? exception = null)
        {
            _exception = exception;
        }

        public int Offset { get; private set; }

        public int Limit { get; private set; }

        public Task<PokemonSourcePage> GetPokemonAsync(
            int offset,
            int limit,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (_exception is not null)
            {
                throw _exception;
            }

            Offset = offset;
            Limit = limit;
            return Task.FromResult(new PokemonSourcePage(
                21,
                [new PokemonSourceResource(
                    "bulbasaur",
                    "https://pokeapi.example/api/v2/pokemon/1/")]));
        }

        public Task<PokemonDetailsSource?> GetPokemonDetailsAsync(
            string normalizedNameOrId,
            CancellationToken cancellationToken)
        {
            throw new NotSupportedException();
        }

        public Task<IReadOnlyList<PokemonSourceResource>> GetAllPokemonResourcesAsync(
            CancellationToken cancellationToken)
        {
            throw new NotSupportedException();
        }
    }
}
