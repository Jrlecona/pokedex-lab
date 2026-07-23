using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using Pokedex.Application.Pokemon;
using Pokedex.Infrastructure.PokeApi.Models;

namespace Pokedex.Infrastructure.PokeApi;

/// <summary>Retrieves Pokémon list resources from PokéAPI.</summary>
public sealed class PokeApiClient : IPokeApiClient
{
    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(30);
    private readonly HttpClient _httpClient;
    private readonly IMemoryCache _cache;

    /// <summary>Initializes the client.</summary>
    public PokeApiClient(HttpClient httpClient, IMemoryCache cache)
    {
        _httpClient = httpClient;
        _cache = cache;
    }

    /// <inheritdoc />
    public async Task<PokemonSourcePage> GetPokemonAsync(
        int offset,
        int limit,
        CancellationToken cancellationToken)
    {
        var cacheKey = $"pokeapi:pokemon:list:{offset}:{limit}";
        if (_cache.TryGetValue(cacheKey, out PokemonSourcePage? cachedPage) && cachedPage is not null)
        {
            return cachedPage;
        }

        try
        {
            using var response = await _httpClient.GetAsync(
                $"pokemon?offset={offset}&limit={limit}",
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new ExternalServiceException(
                    $"PokéAPI returned status code {(int)response.StatusCode}.");
            }

            var externalResponse = await response.Content.ReadFromJsonAsync<PokeApiPokemonListResponse>(
                cancellationToken: cancellationToken);

            if (externalResponse is null || externalResponse.Count < 0 || externalResponse.Results is null)
            {
                throw new InvalidExternalResponseException("PokéAPI returned an incomplete list response.");
            }

            var resources = externalResponse.Results.Select(resource =>
            {
                if (string.IsNullOrWhiteSpace(resource.Name) || string.IsNullOrWhiteSpace(resource.Url))
                {
                    throw new InvalidExternalResponseException(
                        "PokéAPI returned an incomplete Pokémon resource.");
                }

                return new PokemonSourceResource(resource.Name, resource.Url);
            }).ToArray();

            var page = new PokemonSourcePage(externalResponse.Count, resources);
            _cache.Set(cacheKey, page, CacheDuration);
            return page;
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (TaskCanceledException exception)
        {
            throw new ExternalServiceTimeoutException("The PokéAPI request timed out.", exception);
        }
        catch (JsonException exception)
        {
            throw new InvalidExternalResponseException("PokéAPI returned invalid JSON.", exception);
        }
        catch (HttpRequestException exception)
        {
            throw new ExternalServiceException("The PokéAPI request failed.", exception);
        }
    }
}
