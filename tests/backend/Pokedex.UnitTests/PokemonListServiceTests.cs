using Pokedex.Application.Pokemon;

namespace Pokedex.UnitTests;

/// <summary>Verifies Pokémon list use-case behavior.</summary>
public sealed class PokemonListServiceTests
{
    /// <summary>Verifies page-to-offset conversion and public mapping.</summary>
    [Theory]
    [InlineData(1, 20, 0)]
    [InlineData(2, 20, 20)]
    public async Task GetAsync_MapsPaginationAndItems(int page, int pageSize, int expectedOffset)
    {
        var client = new RecordingPokeApiClient(new PokemonSourcePage(
            21,
            [new PokemonSourceResource("mr-mime", "https://example.test/resources/122/")]));
        var service = new PokemonListService(client);

        var result = await service.GetAsync(page, pageSize, CancellationToken.None);

        Assert.Equal(expectedOffset, client.Offset);
        Assert.Equal(pageSize, client.Limit);
        Assert.Equal(2, result.TotalPages);
        var item = Assert.Single(result.Items);
        Assert.Equal(122, item.Id);
        Assert.Equal("mr-mime", item.Name);
        Assert.Equal("Mr Mime", item.DisplayName);
        Assert.EndsWith("/122.png", item.ImageUrl, StringComparison.Ordinal);
    }

    /// <summary>Verifies exact pages do not produce an extra page.</summary>
    [Fact]
    public async Task GetAsync_WithExactPageCount_UsesCeilingDivision()
    {
        var service = new PokemonListService(
            new RecordingPokeApiClient(new PokemonSourcePage(40, [])));

        var result = await service.GetAsync(1, 20, CancellationToken.None);

        Assert.Equal(2, result.TotalPages);
    }

    private sealed class RecordingPokeApiClient(PokemonSourcePage result) : IPokeApiClient
    {
        public int Offset { get; private set; }

        public int Limit { get; private set; }

        public Task<PokemonSourcePage> GetPokemonAsync(
            int offset,
            int limit,
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            Offset = offset;
            Limit = limit;
            return Task.FromResult(result);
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
