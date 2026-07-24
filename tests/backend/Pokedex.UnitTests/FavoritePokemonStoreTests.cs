using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Pokedex.Application.Favorites;
using Pokedex.Infrastructure.Persistence;
using Pokedex.Infrastructure.Persistence.Entities;

namespace Pokedex.UnitTests;

/// <summary>Verifies relational favorite persistence using isolated SQLite databases.</summary>
public sealed class FavoritePokemonStoreTests
{
    /// <summary>Verifies the migration creates a usable schema and data survives contexts.</summary>
    [Fact]
    public async Task Migration_CreatesSchemaVisibleAcrossDbContexts()
    {
        await using var connection = await OpenConnectionAsync();
        var options = CreateOptions(connection);
        await using (var migrationContext = new PokedexDbContext(options))
        {
            await migrationContext.Database.MigrateAsync();
        }

        await using (var writeContext = new PokedexDbContext(options))
        {
            var store = new FavoritePokemonStore(writeContext);
            var result = await store.AddAsync(Record(25), CancellationToken.None);
            Assert.True(result.Created);
        }

        await using var readContext = new PokedexDbContext(options);
        var persisted = await new FavoritePokemonStore(readContext)
            .GetByPokemonIdAsync(25, CancellationToken.None);
        Assert.NotNull(persisted);
        Assert.Equal("pikachu", persisted.Name);
    }

    /// <summary>Verifies insert, Pokémon-number ordering, removal, and idempotent removal.</summary>
    [Fact]
    public async Task Store_ProvidesOrderedCrudBehavior()
    {
        await using var connection = await OpenConnectionAsync();
        await using var context = await CreateMigratedContextAsync(connection);
        var store = new FavoritePokemonStore(context);

        await store.AddAsync(Record(1, createdAt: DateTime.UtcNow.AddMinutes(-1)), CancellationToken.None);
        await store.AddAsync(Record(25, createdAt: DateTime.UtcNow), CancellationToken.None);

        var favorites = await store.GetAllAsync(CancellationToken.None);
        Assert.Equal([1, 25], favorites.Select(favorite => favorite.PokemonId));

        await store.RemoveAsync(25, CancellationToken.None);
        await store.RemoveAsync(25, CancellationToken.None);
        Assert.Null(await store.GetByPokemonIdAsync(25, CancellationToken.None));
    }

    /// <summary>Verifies the unique Pokémon identifier constraint prevents duplicates.</summary>
    [Fact]
    public async Task Database_EnforcesUniquePokemonId()
    {
        await using var connection = await OpenConnectionAsync();
        await using var context = await CreateMigratedContextAsync(connection);
        context.FavoritePokemon.Add(Entity(25));
        context.FavoritePokemon.Add(Entity(25));

        await Assert.ThrowsAsync<DbUpdateException>(() => context.SaveChangesAsync());
    }

    /// <summary>Verifies required fields are enforced by SQLite.</summary>
    [Fact]
    public async Task Database_EnforcesRequiredColumns()
    {
        await using var connection = await OpenConnectionAsync();
        await using var context = await CreateMigratedContextAsync(connection);
        await using var command = connection.CreateCommand();
        command.CommandText =
            """
            INSERT INTO FavoritePokemon
                (PokemonId, Name, DisplayName, ImageUrl, CreatedAtUtc)
            VALUES
                (25, NULL, 'Pikachu', 'https://images.test/25.png', '2026-07-23T18:00:00Z');
            """;

        await Assert.ThrowsAsync<SqliteException>(() => command.ExecuteNonQueryAsync());
    }

    private static async Task<SqliteConnection> OpenConnectionAsync()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        await connection.OpenAsync();
        return connection;
    }

    private static DbContextOptions<PokedexDbContext> CreateOptions(SqliteConnection connection)
    {
        return new DbContextOptionsBuilder<PokedexDbContext>()
            .UseSqlite(connection)
            .Options;
    }

    private static async Task<PokedexDbContext> CreateMigratedContextAsync(
        SqliteConnection connection)
    {
        var context = new PokedexDbContext(CreateOptions(connection));
        await context.Database.MigrateAsync();
        return context;
    }

    private static FavoritePokemonRecord Record(
        int id,
        string name = "pikachu",
        DateTime? createdAt = null)
    {
        return new FavoritePokemonRecord(
            id,
            name,
            char.ToUpperInvariant(name[0]) + name[1..],
            $"https://images.test/{id}.png",
            createdAt ?? DateTime.UtcNow);
    }

    private static FavoritePokemonEntity Entity(int id)
    {
        return new FavoritePokemonEntity
        {
            PokemonId = id,
            Name = "pikachu",
            DisplayName = "Pikachu",
            ImageUrl = "https://images.test/25.png",
            CreatedAtUtc = DateTime.UtcNow,
        };
    }
}
