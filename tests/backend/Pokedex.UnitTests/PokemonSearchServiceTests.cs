using Pokedex.Application.Pokemon;

namespace Pokedex.UnitTests;

/// <summary>Verifies Pokémon search validation, matching, ranking, and pagination.</summary>
public sealed class PokemonSearchServiceTests
{
    private static readonly PokemonSourceResource[] Resources =
    [
        Resource(6, "charizard"),
        Resource(5, "charmeleon"),
        Resource(4, "charmander"),
        Resource(25, "pikachu"),
        Resource(122, "mr-mime"),
        Resource(772, "type-null"),
        Resource(1004, "chi-yu"),
        Resource(1005, "roaring-moon"),
    ];

    /// <summary>Verifies trimming and invariant case normalization.</summary>
    [Theory]
    [InlineData(" PIKA ", "pika")]
    [InlineData("Mr-Mime", "mr-mime")]
    [InlineData("25", "25")]
    public void Normalize_WithValidQuery_ReturnsCanonicalValue(string query, string expected)
    {
        Assert.Equal(expected, PokemonSearchQuery.Normalize(query));
    }

    /// <summary>Verifies empty, malformed, and excessive queries are rejected.</summary>
    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("-1")]
    [InlineData("mr mime")]
    [InlineData("name/path")]
    public void Normalize_WithInvalidQuery_ThrowsValidationFailure(string query)
    {
        Assert.Throws<InvalidPokemonSearchQueryException>(
            () => PokemonSearchQuery.Normalize(query));
    }

    /// <summary>Verifies excessive query length is rejected.</summary>
    [Fact]
    public void Normalize_WithExcessiveLength_ThrowsValidationFailure()
    {
        Assert.Throws<InvalidPokemonSearchQueryException>(
            () => PokemonSearchQuery.Normalize(new string('a', 101)));
    }

    /// <summary>Verifies numeric search matches only the exact Pokémon ID.</summary>
    [Fact]
    public async Task SearchAsync_WithNumericQuery_ReturnsExactIdentifier()
    {
        var result = await CreateService().SearchAsync("25", 1, 20, CancellationToken.None);

        var item = Assert.Single(result.Items);
        Assert.Equal(25, item.Id);
        Assert.Equal("pikachu", item.Name);
    }

    /// <summary>Verifies partial-name matching and stable prefix ID ordering.</summary>
    [Fact]
    public async Task SearchAsync_WithPartialName_RanksAndOrdersMatches()
    {
        var result = await CreateService().SearchAsync("char", 1, 20, CancellationToken.None);

        Assert.Equal([4, 5, 6], result.Items.Select(item => item.Id));
    }

    /// <summary>Verifies exact, prefix, and contains groups are ranked deterministically.</summary>
    [Fact]
    public async Task SearchAsync_WithTextQuery_UsesDocumentedRanking()
    {
        var resources = new[]
        {
            Resource(3, "x-pika"),
            Resource(2, "pikachu"),
            Resource(1, "pika"),
        };
        var service = new PokemonSearchService(new SearchClient(resources));

        var result = await service.SearchAsync("PIKA", 1, 20, CancellationToken.None);

        Assert.Equal([1, 2, 3], result.Items.Select(item => item.Id));
    }

    /// <summary>Verifies contains matching supports canonical hyphenated names.</summary>
    [Theory]
    [InlineData("mime", "mr-mime")]
    [InlineData("null", "type-null")]
    public async Task SearchAsync_WithContainsQuery_ReturnsExpectedName(
        string query,
        string expectedName)
    {
        var result = await CreateService().SearchAsync(query, 1, 20, CancellationToken.None);

        Assert.Equal(expectedName, Assert.Single(result.Items).Name);
    }

    /// <summary>Verifies pagination happens after filtering and supports pages beyond results.</summary>
    [Fact]
    public async Task SearchAsync_WithPagination_ReturnsStableMetadata()
    {
        var first = await CreateService().SearchAsync("char", 1, 2, CancellationToken.None);
        var beyond = await CreateService().SearchAsync("char", 3, 2, CancellationToken.None);

        Assert.Equal(3, first.TotalCount);
        Assert.Equal(2, first.TotalPages);
        Assert.Equal([4, 5], first.Items.Select(item => item.Id));
        Assert.Empty(beyond.Items);
        Assert.Equal(3, beyond.TotalCount);
        Assert.Equal(2, beyond.TotalPages);
    }

    /// <summary>Verifies no matches return successful empty metadata.</summary>
    [Fact]
    public async Task SearchAsync_WithNoMatches_ReturnsEmptyPage()
    {
        var result = await CreateService().SearchAsync("zzzz", 1, 20, CancellationToken.None);

        Assert.Equal(0, result.TotalCount);
        Assert.Equal(0, result.TotalPages);
        Assert.Empty(result.Items);
    }

    /// <summary>Verifies cancellation propagates while loading the index.</summary>
    [Fact]
    public async Task SearchAsync_WhenIndexLoadIsCancelled_PropagatesCancellation()
    {
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();
        var service = new PokemonSearchService(new SearchClient(Resources));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => service.SearchAsync("pika", 1, 20, cancellation.Token));
    }

    /// <summary>Verifies malformed index resource URLs are controlled failures.</summary>
    [Fact]
    public async Task SearchAsync_WithMalformedResourceUrl_ThrowsControlledFailure()
    {
        var service = new PokemonSearchService(
            new SearchClient([new PokemonSourceResource("pikachu", "not-a-url")]));

        await Assert.ThrowsAsync<InvalidExternalResponseException>(
            () => service.SearchAsync("pika", 1, 20, CancellationToken.None));
    }

    private static PokemonSearchService CreateService()
    {
        return new PokemonSearchService(new SearchClient(Resources));
    }

    private static PokemonSourceResource Resource(int id, string name)
    {
        return new PokemonSourceResource(name, $"https://example.test/pokemon/{id}/");
    }

    private sealed class SearchClient(
        IReadOnlyList<PokemonSourceResource> resources) : IPokeApiClient
    {
        public Task<IReadOnlyList<PokemonSourceResource>> GetAllPokemonResourcesAsync(
            CancellationToken cancellationToken)
        {
            cancellationToken.ThrowIfCancellationRequested();
            return Task.FromResult(resources);
        }

        public Task<PokemonSourcePage> GetPokemonAsync(
            int offset,
            int limit,
            CancellationToken cancellationToken)
        {
            throw new NotSupportedException();
        }

        public Task<PokemonDetailsSource?> GetPokemonDetailsAsync(
            string normalizedNameOrId,
            CancellationToken cancellationToken)
        {
            throw new NotSupportedException();
        }
    }
}
