using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using Pokedex.Application.Pokemon;
using Pokedex.Infrastructure.PokeApi;

namespace Pokedex.UnitTests;

/// <summary>Verifies the typed PokéAPI client without network access.</summary>
public sealed class PokeApiClientTests
{
    private const string ValidJson =
        """
        {
          "count": 3,
          "results": [
            { "name": "bulbasaur", "url": "https://pokeapi.co/api/v2/pokemon/1/" }
          ]
        }
        """;
    private const string ValidDetailsJson =
        """
        {
          "id": 25,
          "name": "pikachu",
          "height": 4,
          "weight": 60,
          "types": [{ "slot": 1, "type": { "name": "electric" } }],
          "abilities": [
            { "slot": 1, "is_hidden": false, "ability": { "name": "static" } },
            { "slot": 3, "is_hidden": true, "ability": { "name": "lightning-rod" } }
          ],
          "stats": [
            { "base_stat": 35, "stat": { "name": "hp" } },
            { "base_stat": 55, "stat": { "name": "attack" } },
            { "base_stat": 40, "stat": { "name": "defense" } },
            { "base_stat": 50, "stat": { "name": "special-attack" } },
            { "base_stat": 50, "stat": { "name": "special-defense" } },
            { "base_stat": 90, "stat": { "name": "speed" } }
          ]
        }
        """;

    /// <summary>Verifies relative request construction and deserialization.</summary>
    [Fact]
    public async Task GetPokemonAsync_WithSuccess_UsesExpectedRequest()
    {
        var handler = new RecordingHandler(_ => JsonResponse(HttpStatusCode.OK, ValidJson));
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var client = CreateClient(handler, cache);

        var result = await client.GetPokemonAsync(20, 10, CancellationToken.None);

        Assert.Equal("https://pokeapi.test/api/v2/pokemon?offset=20&limit=10", handler.RequestUri);
        Assert.Equal(3, result.TotalCount);
        Assert.Equal("bulbasaur", Assert.Single(result.Items).Name);
    }

    /// <summary>Verifies successful responses are cached by pagination values.</summary>
    [Fact]
    public async Task GetPokemonAsync_RepeatedPage_UsesCache()
    {
        var handler = new RecordingHandler(_ => JsonResponse(HttpStatusCode.OK, ValidJson));
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var client = CreateClient(handler, cache);

        await client.GetPokemonAsync(0, 20, CancellationToken.None);
        await client.GetPokemonAsync(0, 20, CancellationToken.None);

        Assert.Equal(1, handler.CallCount);
    }

    /// <summary>Verifies failures are not cached.</summary>
    [Fact]
    public async Task GetPokemonAsync_FailedResponse_IsNotCached()
    {
        var handler = new RecordingHandler(_ => JsonResponse(HttpStatusCode.BadGateway, "{}"));
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var client = CreateClient(handler, cache);

        await Assert.ThrowsAsync<ExternalServiceException>(
            () => client.GetPokemonAsync(0, 20, CancellationToken.None));
        await Assert.ThrowsAsync<ExternalServiceException>(
            () => client.GetPokemonAsync(0, 20, CancellationToken.None));

        Assert.Equal(2, handler.CallCount);
    }

    /// <summary>Verifies invalid JSON becomes a controlled upstream failure.</summary>
    [Fact]
    public async Task GetPokemonAsync_WithInvalidJson_ThrowsControlledFailure()
    {
        var handler = new RecordingHandler(_ => JsonResponse(HttpStatusCode.OK, "{ invalid"));
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var client = CreateClient(handler, cache);

        await Assert.ThrowsAsync<InvalidExternalResponseException>(
            () => client.GetPokemonAsync(0, 20, CancellationToken.None));
    }

    /// <summary>Verifies caller cancellation propagates unchanged.</summary>
    [Fact]
    public async Task GetPokemonAsync_WhenCallerCancels_PropagatesCancellation()
    {
        var handler = new RecordingHandler(
            async (_, cancellationToken) =>
            {
                await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
                return JsonResponse(HttpStatusCode.OK, ValidJson);
            });
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var client = CreateClient(handler, cache);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => client.GetPokemonAsync(0, 20, cancellation.Token));
    }

    /// <summary>Verifies details requests support normalized names and numeric identifiers.</summary>
    [Theory]
    [InlineData("pikachu", "https://pokeapi.test/api/v2/pokemon/pikachu")]
    [InlineData("25", "https://pokeapi.test/api/v2/pokemon/25")]
    public async Task GetPokemonDetailsAsync_WithSuccess_UsesExpectedPathAndDeserializes(
        string identifier,
        string expectedUri)
    {
        var handler = new RecordingHandler(_ => JsonResponse(HttpStatusCode.OK, ValidDetailsJson));
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var client = CreateClient(handler, cache);

        var result = await client.GetPokemonDetailsAsync(identifier, CancellationToken.None);

        Assert.Equal(expectedUri, handler.RequestUri);
        Assert.NotNull(result);
        Assert.Equal(25, result.Id);
        Assert.Equal("electric", Assert.Single(result.Types).Name);
        Assert.True(result.Abilities[1].IsHidden);
        Assert.Equal(6, result.Stats.Count);
    }

    /// <summary>Verifies details 404 responses are returned as not found and are not cached.</summary>
    [Fact]
    public async Task GetPokemonDetailsAsync_WithNotFound_ReturnsNullWithoutCaching()
    {
        var handler = new RecordingHandler(_ => JsonResponse(HttpStatusCode.NotFound, "{}"));
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var client = CreateClient(handler, cache);

        Assert.Null(await client.GetPokemonDetailsAsync("missing", CancellationToken.None));
        Assert.Null(await client.GetPokemonDetailsAsync("missing", CancellationToken.None));
        Assert.Equal(2, handler.CallCount);
    }

    /// <summary>Verifies successful detail responses are cached.</summary>
    [Fact]
    public async Task GetPokemonDetailsAsync_RepeatedLookup_UsesCache()
    {
        var handler = new RecordingHandler(_ => JsonResponse(HttpStatusCode.OK, ValidDetailsJson));
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var client = CreateClient(handler, cache);

        await client.GetPokemonDetailsAsync("pikachu", CancellationToken.None);
        await client.GetPokemonDetailsAsync("pikachu", CancellationToken.None);

        Assert.Equal(1, handler.CallCount);
    }

    /// <summary>Verifies details upstream and JSON failures remain controlled and uncached.</summary>
    [Theory]
    [InlineData(HttpStatusCode.InternalServerError, "{}")]
    [InlineData(HttpStatusCode.OK, "{ invalid")]
    public async Task GetPokemonDetailsAsync_WithFailure_ThrowsWithoutCaching(
        HttpStatusCode status,
        string json)
    {
        var handler = new RecordingHandler(_ => JsonResponse(status, json));
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var client = CreateClient(handler, cache);

        await Assert.ThrowsAnyAsync<ExternalServiceException>(
            () => client.GetPokemonDetailsAsync("pikachu", CancellationToken.None));
        await Assert.ThrowsAnyAsync<ExternalServiceException>(
            () => client.GetPokemonDetailsAsync("pikachu", CancellationToken.None));
        Assert.Equal(2, handler.CallCount);
    }

    /// <summary>Verifies details cancellation propagates unchanged.</summary>
    [Fact]
    public async Task GetPokemonDetailsAsync_WhenCallerCancels_PropagatesCancellation()
    {
        var handler = new RecordingHandler(
            async (_, cancellationToken) =>
            {
                await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
                return JsonResponse(HttpStatusCode.OK, ValidDetailsJson);
            });
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var client = CreateClient(handler, cache);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => client.GetPokemonDetailsAsync("pikachu", cancellation.Token));
    }

    /// <summary>Verifies the complete resource index uses controlled pagination and is cached.</summary>
    [Fact]
    public async Task GetAllPokemonResourcesAsync_WithMultiplePages_LoadsAndCachesCompleteIndex()
    {
        var handler = new RecordingHandler(request =>
        {
            var uri = request.RequestUri?.ToString() ?? string.Empty;
            return uri.Contains("offset=0", StringComparison.Ordinal)
                ? JsonResponse(HttpStatusCode.OK, ResourceListJson(201, 1, 200))
                : JsonResponse(HttpStatusCode.OK, ResourceListJson(201, 201, 1));
        });
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var client = CreateClient(handler, cache);

        var first = await client.GetAllPokemonResourcesAsync(CancellationToken.None);
        var cached = await client.GetAllPokemonResourcesAsync(CancellationToken.None);

        Assert.Equal(201, first.Count);
        Assert.Equal("pokemon-201", first[^1].Name);
        Assert.Same(first, cached);
        Assert.Equal(2, handler.CallCount);
    }

    /// <summary>Verifies failed index loads are never cached.</summary>
    [Fact]
    public async Task GetAllPokemonResourcesAsync_WithFailure_DoesNotCacheIndex()
    {
        var handler = new RecordingHandler(_ => JsonResponse(HttpStatusCode.BadGateway, "{}"));
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var client = CreateClient(handler, cache);

        await Assert.ThrowsAsync<ExternalServiceException>(
            () => client.GetAllPokemonResourcesAsync(CancellationToken.None));
        await Assert.ThrowsAsync<ExternalServiceException>(
            () => client.GetAllPokemonResourcesAsync(CancellationToken.None));

        Assert.Equal(2, handler.CallCount);
    }

    /// <summary>Verifies invalid index JSON is controlled and not cached.</summary>
    [Fact]
    public async Task GetAllPokemonResourcesAsync_WithInvalidJson_ThrowsControlledFailure()
    {
        var handler = new RecordingHandler(_ => JsonResponse(HttpStatusCode.OK, "{ invalid"));
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var client = CreateClient(handler, cache);

        await Assert.ThrowsAsync<InvalidExternalResponseException>(
            () => client.GetAllPokemonResourcesAsync(CancellationToken.None));
    }

    /// <summary>Verifies cancellation propagates while the index is loading.</summary>
    [Fact]
    public async Task GetAllPokemonResourcesAsync_WhenCancelled_PropagatesCancellation()
    {
        var handler = new RecordingHandler(
            async (_, cancellationToken) =>
            {
                await Task.Delay(Timeout.InfiniteTimeSpan, cancellationToken);
                return JsonResponse(HttpStatusCode.OK, ResourceListJson(1, 1, 1));
            });
        using var cache = new MemoryCache(new MemoryCacheOptions());
        var client = CreateClient(handler, cache);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => client.GetAllPokemonResourcesAsync(cancellation.Token));
    }

    private static PokeApiClient CreateClient(RecordingHandler handler, IMemoryCache cache)
    {
        return new PokeApiClient(
            new HttpClient(handler)
            {
                BaseAddress = new Uri("https://pokeapi.test/api/v2/"),
            },
            cache);
    }

    private static HttpResponseMessage JsonResponse(HttpStatusCode status, string json)
    {
        return new HttpResponseMessage(status)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json"),
        };
    }

    private static string ResourceListJson(int count, int firstId, int itemCount)
    {
        return JsonSerializer.Serialize(new
        {
            count,
            results = Enumerable.Range(firstId, itemCount).Select(id => new
            {
                name = $"pokemon-{id}",
                url = $"https://pokeapi.test/api/v2/pokemon/{id}/",
            }),
        });
    }

    private sealed class RecordingHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> _response;

        public RecordingHandler(Func<HttpRequestMessage, HttpResponseMessage> response)
            : this((request, _) => Task.FromResult(response(request)))
        {
        }

        public RecordingHandler(
            Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> response)
        {
            _response = response;
        }

        public int CallCount { get; private set; }

        public string? RequestUri { get; private set; }

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request,
            CancellationToken cancellationToken)
        {
            CallCount++;
            RequestUri = request.RequestUri?.ToString();
            return _response(request, cancellationToken);
        }
    }
}
