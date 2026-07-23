using System.Net;
using System.Text;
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
