using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Pokedex.Application.Favorites;
using Pokedex.Application.Pokemon;
using Pokedex.Infrastructure.Persistence;

namespace Pokedex.IntegrationTests;

/// <summary>Verifies favorites through the API with an isolated relational database.</summary>
public sealed class FavoritesEndpointTests
{
    /// <summary>Verifies the complete create, duplicate, read, list, and delete lifecycle.</summary>
    [Fact]
    public async Task Favorites_Lifecycle_IsPersistedAndIdempotent()
    {
        await using var fixture = await FavoritesApplication.CreateAsync();
        using var client = fixture.Application.CreateClient();
        var request = Request();

        using var emptyResponse = await client.GetAsync("/api/favorites");
        Assert.Equal("[]", await emptyResponse.Content.ReadAsStringAsync());

        using var createdResponse = await client.PostAsJsonAsync("/api/favorites", request);
        var created = await createdResponse.Content.ReadFromJsonAsync<FavoritePokemonDto>();
        Assert.Equal(HttpStatusCode.Created, createdResponse.StatusCode);
        Assert.Equal("/api/favorites/25", createdResponse.Headers.Location?.AbsolutePath);
        Assert.NotNull(created);
        Assert.Equal(25, created.PokemonId);
        Assert.Equal("pikachu", created.Name);
        Assert.Equal(DateTimeKind.Utc, created.CreatedAtUtc.Kind);

        using var duplicateResponse = await client.PostAsJsonAsync(
            "/api/favorites",
            request with { DisplayName = "Changed" });
        var duplicate = await duplicateResponse.Content.ReadFromJsonAsync<FavoritePokemonDto>();
        Assert.Equal(HttpStatusCode.OK, duplicateResponse.StatusCode);
        Assert.Equal(created, duplicate);

        var all = await client.GetFromJsonAsync<FavoritePokemonDto[]>("/api/favorites");
        Assert.NotNull(all);
        Assert.Single(all);

        var byId = await client.GetFromJsonAsync<FavoritePokemonDto>("/api/favorites/25");
        Assert.Equal(created, byId);

        using var deleted = await client.DeleteAsync("/api/favorites/25");
        using var deletedAgain = await client.DeleteAsync("/api/favorites/25");
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deletedAgain.StatusCode);
        Assert.Empty(await client.GetFromJsonAsync<FavoritePokemonDto[]>("/api/favorites") ?? []);
    }

    /// <summary>Verifies favorites are returned by ascending Pokémon number.</summary>
    [Fact]
    public async Task GetFavorites_ReturnsAscendingPokemonNumberOrder()
    {
        await using var fixture = await FavoritesApplication.CreateAsync();
        using var client = fixture.Application.CreateClient();

        using var charizardResponse = await client.PostAsJsonAsync(
            "/api/favorites",
            new AddFavoritePokemonRequest(
                6,
                "charizard",
                "Charizard",
                "https://images.test/6.png"));
        using var bulbasaurResponse = await client.PostAsJsonAsync(
            "/api/favorites",
            new AddFavoritePokemonRequest(
                1,
                "bulbasaur",
                "Bulbasaur",
                "https://images.test/1.png"));

        charizardResponse.EnsureSuccessStatusCode();
        bulbasaurResponse.EnsureSuccessStatusCode();
        var favorites = await client.GetFromJsonAsync<FavoritePokemonDto[]>("/api/favorites");

        Assert.NotNull(favorites);
        Assert.Equal([1, 6], favorites.Select(favorite => favorite.PokemonId));
    }

    /// <summary>Verifies missing and invalid identifiers return safe Problem Details.</summary>
    [Theory]
    [InlineData("/api/favorites/999", HttpStatusCode.NotFound)]
    [InlineData("/api/favorites/0", HttpStatusCode.BadRequest)]
    public async Task GetFavorite_WithMissingOrInvalidId_ReturnsProblemDetails(
        string path,
        HttpStatusCode expectedStatus)
    {
        await using var fixture = await FavoritesApplication.CreateAsync();
        using var client = fixture.Application.CreateClient();

        using var response = await client.GetAsync(path);
        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());

        Assert.Equal(expectedStatus, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
        Assert.Equal((int)expectedStatus, document.RootElement.GetProperty("status").GetInt32());
    }

    /// <summary>Verifies structurally invalid requests return 400 Problem Details.</summary>
    [Theory]
    [InlineData(0, "pikachu", "Pikachu", "https://images.test/25.png")]
    [InlineData(25, "not valid", "Pikachu", "https://images.test/25.png")]
    [InlineData(25, "pikachu", "", "https://images.test/25.png")]
    [InlineData(25, "pikachu", "Pikachu", "relative.png")]
    public async Task AddFavorite_WithInvalidRequest_ReturnsProblemDetails(
        int pokemonId,
        string name,
        string displayName,
        string imageUrl)
    {
        await using var fixture = await FavoritesApplication.CreateAsync();
        using var client = fixture.Application.CreateClient();

        using var response = await client.PostAsJsonAsync(
            "/api/favorites",
            new AddFavoritePokemonRequest(pokemonId, name, displayName, imageUrl));

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    /// <summary>Verifies database failures return generic Problem Details without provider data.</summary>
    [Fact]
    public async Task GetFavorites_WhenDatabaseFails_ReturnsSafeProblemDetails()
    {
        await using var fixture = await FavoritesApplication.CreateAsync();
        using var client = fixture.Application.CreateClient();
        await fixture.Connection.CloseAsync();

        using var response = await client.GetAsync("/api/favorites");
        var content = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.InternalServerError, response.StatusCode);
        Assert.DoesNotContain("SQLite", content, StringComparison.OrdinalIgnoreCase);
        Assert.DoesNotContain("Data Source", content, StringComparison.OrdinalIgnoreCase);
    }

    /// <summary>Verifies existing Pokémon and platform endpoints remain operational.</summary>
    [Theory]
    [InlineData("/health")]
    [InlineData("/openapi/v1.json")]
    [InlineData("/swagger")]
    [InlineData("/api/pokemon")]
    [InlineData("/api/pokemon/pikachu")]
    [InlineData("/api/pokemon/search?query=pika")]
    public async Task ExistingEndpoints_AfterFavoritesRegistration_RemainSuccessful(string path)
    {
        await using var fixture = await FavoritesApplication.CreateAsync();
        using var client = fixture.Application.CreateClient();

        using var response = await client.GetAsync(path);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private static AddFavoritePokemonRequest Request()
    {
        return new AddFavoritePokemonRequest(
            25,
            "PIKACHU",
            " Pikachu ",
            "https://images.test/25.png");
    }

    private sealed class FavoritesApplication : IAsyncDisposable
    {
        private FavoritesApplication(
            WebApplicationFactory<Program> application,
            SqliteConnection connection)
        {
            Application = application;
            Connection = connection;
        }

        public WebApplicationFactory<Program> Application { get; }

        public SqliteConnection Connection { get; }

        public static async Task<FavoritesApplication> CreateAsync()
        {
            var connection = new SqliteConnection("Data Source=:memory:");
            await connection.OpenAsync();
            var application = new WebApplicationFactory<Program>()
                .WithWebHostBuilder(builder =>
                {
                    builder.UseEnvironment("Development");
                    builder.ConfigureServices(services =>
                    {
                        services.RemoveAll<DbContextOptions<PokedexDbContext>>();
                        services.AddDbContext<PokedexDbContext>(
                            options => options.UseSqlite(connection));
                        services.RemoveAll<IPokeApiClient>();
                        services.AddSingleton<IPokeApiClient>(new FakePokeApiClient());
                    });
                });

            using var scope = application.Services.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<PokedexDbContext>();
            await dbContext.Database.MigrateAsync();
            return new FavoritesApplication(application, connection);
        }

        public async ValueTask DisposeAsync()
        {
            await Application.DisposeAsync();
            await Connection.DisposeAsync();
        }
    }

    private sealed class FakePokeApiClient : IPokeApiClient
    {
        private static readonly PokemonSourceResource Pikachu =
            new("pikachu", "https://example.test/pokemon/25/");

        public Task<PokemonSourcePage> GetPokemonAsync(
            int offset,
            int limit,
            CancellationToken cancellationToken)
        {
            return Task.FromResult(new PokemonSourcePage(1, [Pikachu]));
        }

        public Task<IReadOnlyList<PokemonSourceResource>> GetAllPokemonResourcesAsync(
            CancellationToken cancellationToken)
        {
            return Task.FromResult<IReadOnlyList<PokemonSourceResource>>([Pikachu]);
        }

        public Task<PokemonDetailsSource?> GetPokemonDetailsAsync(
            string normalizedNameOrId,
            CancellationToken cancellationToken)
        {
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
    }
}
