using Pokedex.Application.Favorites;

namespace Pokedex.UnitTests;

/// <summary>Verifies favorites application rules without EF Core.</summary>
public sealed class FavoritePokemonServiceTests
{
    private static readonly DateTimeOffset Now = new(2026, 7, 23, 18, 0, 0, TimeSpan.Zero);

    /// <summary>Verifies input normalization and server timestamp assignment.</summary>
    [Fact]
    public async Task AddAsync_WithValidInput_NormalizesAndAssignsServerTime()
    {
        var store = new FakeFavoritePokemonStore();
        var service = CreateService(store);

        var result = await service.AddAsync(
            new AddFavoritePokemonRequest(
                25,
                " PIKACHU ",
                " Pikachu ",
                " https://images.test/25.png "),
            CancellationToken.None);

        Assert.True(result.Created);
        Assert.Equal("pikachu", result.Favorite.Name);
        Assert.Equal("Pikachu", result.Favorite.DisplayName);
        Assert.Equal(Now.UtcDateTime, result.Favorite.CreatedAtUtc);
        Assert.Equal(DateTimeKind.Utc, result.Favorite.CreatedAtUtc.Kind);
    }

    /// <summary>Verifies structurally invalid favorite snapshots are rejected.</summary>
    [Theory]
    [InlineData(0, "pikachu", "Pikachu", "https://images.test/25.png")]
    [InlineData(25, "", "Pikachu", "https://images.test/25.png")]
    [InlineData(25, "Mr Mime", "Mr Mime", "https://images.test/122.png")]
    [InlineData(25, "pikachu", "", "https://images.test/25.png")]
    [InlineData(25, "pikachu", "Pikachu", "relative/image.png")]
    [InlineData(25, "pikachu", "Pikachu", "file:///tmp/image.png")]
    public async Task AddAsync_WithInvalidInput_Throws(
        int pokemonId,
        string name,
        string displayName,
        string imageUrl)
    {
        var service = CreateService(new FakeFavoritePokemonStore());

        await Assert.ThrowsAsync<InvalidFavoritePokemonException>(() => service.AddAsync(
            new AddFavoritePokemonRequest(pokemonId, name, displayName, imageUrl),
            CancellationToken.None));
    }

    /// <summary>Verifies duplicate adds return the original persisted snapshot.</summary>
    [Fact]
    public async Task AddAsync_WhenFavoriteExists_ReturnsExistingWithoutDuplicate()
    {
        var existing = Record(25, "pikachu", Now.UtcDateTime.AddDays(-1));
        var store = new FakeFavoritePokemonStore([existing]);
        var service = CreateService(store);

        var result = await service.AddAsync(
            new AddFavoritePokemonRequest(
                25,
                "pikachu",
                "Changed",
                "https://images.test/changed.png"),
            CancellationToken.None);

        Assert.False(result.Created);
        Assert.Equal("Pikachu", result.Favorite.DisplayName);
        Assert.Single(await store.GetAllAsync(CancellationToken.None));
    }

    /// <summary>Verifies Pokémon-number ordering is preserved from the persistence boundary.</summary>
    [Fact]
    public async Task GetAllAsync_ReturnsDeterministicStoreOrder()
    {
        var store = new FakeFavoritePokemonStore(
        [
            Record(1, "bulbasaur", Now.UtcDateTime.AddMinutes(-1)),
            Record(25, "pikachu", Now.UtcDateTime),
        ]);
        var service = CreateService(store);

        var favorites = await service.GetAllAsync(CancellationToken.None);

        Assert.Equal([1, 25], favorites.Select(favorite => favorite.PokemonId));
        Assert.DoesNotContain(
            typeof(FavoritePokemonDto).GetProperties(),
            property => property.Name == "Id");
    }

    /// <summary>Verifies removing present and absent favorites is idempotent.</summary>
    [Fact]
    public async Task RemoveAsync_IsIdempotent()
    {
        var store = new FakeFavoritePokemonStore([Record(25, "pikachu", Now.UtcDateTime)]);
        var service = CreateService(store);

        await service.RemoveAsync(25, CancellationToken.None);
        await service.RemoveAsync(25, CancellationToken.None);

        Assert.Empty(await store.GetAllAsync(CancellationToken.None));
    }

    private static FavoritePokemonService CreateService(FakeFavoritePokemonStore store)
    {
        return new FavoritePokemonService(store, new FixedTimeProvider(Now));
    }

    private static FavoritePokemonRecord Record(int id, string name, DateTime createdAtUtc)
    {
        return new FavoritePokemonRecord(
            id,
            name,
            char.ToUpperInvariant(name[0]) + name[1..],
            $"https://images.test/{id}.png",
            createdAtUtc);
    }

    private sealed class FixedTimeProvider : TimeProvider
    {
        private readonly DateTimeOffset _now;

        public FixedTimeProvider(DateTimeOffset now)
        {
            _now = now;
        }

        public override DateTimeOffset GetUtcNow() => _now;
    }

    private sealed class FakeFavoritePokemonStore : IFavoritePokemonStore
    {
        private readonly List<FavoritePokemonRecord> _favorites;

        public FakeFavoritePokemonStore(IEnumerable<FavoritePokemonRecord>? favorites = null)
        {
            _favorites = favorites?.ToList() ?? [];
        }

        public Task<IReadOnlyList<FavoritePokemonRecord>> GetAllAsync(
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult<IReadOnlyList<FavoritePokemonRecord>>([.. _favorites]);
        }

        public Task<FavoritePokemonRecord?> GetByPokemonIdAsync(
            int pokemonId,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(_favorites.SingleOrDefault(
                favorite => favorite.PokemonId == pokemonId));
        }

        public Task<FavoritePokemonStoreAddResult> AddAsync(
            FavoritePokemonRecord favorite,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            var existing = _favorites.SingleOrDefault(
                candidate => candidate.PokemonId == favorite.PokemonId);
            if (existing is not null)
            {
                return Task.FromResult(new FavoritePokemonStoreAddResult(existing, false));
            }

            _favorites.Add(favorite);
            return Task.FromResult(new FavoritePokemonStoreAddResult(favorite, true));
        }

        public Task RemoveAsync(int pokemonId, CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            _favorites.RemoveAll(favorite => favorite.PokemonId == pokemonId);
            return Task.CompletedTask;
        }
    }
}
