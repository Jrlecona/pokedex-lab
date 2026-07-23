using Pokedex.Application.Pokemon;

namespace Pokedex.UnitTests;

/// <summary>Verifies Pokémon details use-case behavior.</summary>
public sealed class PokemonDetailsServiceTests
{
    /// <summary>Verifies normalized lookup and cancellation propagation.</summary>
    [Fact]
    public async Task GetAsync_NormalizesNameAndPropagatesCancellation()
    {
        using var cancellation = new CancellationTokenSource();
        var client = new RecordingClient(PokemonDetailsMapperTests.CreateSource());
        var service = new PokemonDetailsService(client);

        var result = await service.GetAsync(" PIKACHU ", cancellation.Token);

        Assert.NotNull(result);
        Assert.Equal("pikachu", client.Identifier);
        Assert.Equal(cancellation.Token, client.CancellationToken);
    }

    /// <summary>Verifies an upstream not-found result remains not found.</summary>
    [Fact]
    public async Task GetAsync_WhenSourceIsMissing_ReturnsNull()
    {
        var service = new PokemonDetailsService(new RecordingClient(null));

        var result = await service.GetAsync("unknown", CancellationToken.None);

        Assert.Null(result);
    }

    private sealed class RecordingClient(PokemonDetailsSource? result) : IPokeApiClient
    {
        public string? Identifier { get; private set; }

        public CancellationToken CancellationToken { get; private set; }

        public Task<PokemonDetailsSource?> GetPokemonDetailsAsync(
            string normalizedNameOrId,
            CancellationToken cancellationToken)
        {
            Identifier = normalizedNameOrId;
            CancellationToken = cancellationToken;
            return Task.FromResult(result);
        }

        public Task<PokemonSourcePage> GetPokemonAsync(
            int offset,
            int limit,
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
