using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Caching.Memory;
using Pokedex.Application.Pokemon;
using Pokedex.Infrastructure.PokeApi.Models;

namespace Pokedex.Infrastructure.PokeApi;

/// <summary>Retrieves Pokémon list resources from PokéAPI.</summary>
public sealed class PokeApiClient : IPokeApiClient
{
    private static readonly TimeSpan ListCacheDuration = TimeSpan.FromMinutes(30);
    private static readonly TimeSpan DetailsCacheDuration = TimeSpan.FromHours(24);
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
            _cache.Set(cacheKey, page, ListCacheDuration);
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

    /// <inheritdoc />
    public async Task<PokemonDetailsSource?> GetPokemonDetailsAsync(
        string normalizedNameOrId,
        CancellationToken cancellationToken)
    {
        var cacheKey = $"pokeapi:pokemon:details:{normalizedNameOrId}";
        if (_cache.TryGetValue(cacheKey, out PokemonDetailsSource? cachedDetails)
            && cachedDetails is not null)
        {
            return cachedDetails;
        }

        try
        {
            var routeValue = Uri.EscapeDataString(normalizedNameOrId);
            using var response = await _httpClient.GetAsync(
                $"pokemon/{routeValue}",
                cancellationToken);

            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            {
                return null;
            }

            if (!response.IsSuccessStatusCode)
            {
                throw new ExternalServiceException(
                    $"PokéAPI returned status code {(int)response.StatusCode}.");
            }

            var externalResponse =
                await response.Content.ReadFromJsonAsync<PokeApiPokemonDetailsResponse>(
                    cancellationToken: cancellationToken);
            var details = MapDetails(externalResponse);
            _cache.Set(cacheKey, details, DetailsCacheDuration);
            return details;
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

    private static PokemonDetailsSource MapDetails(PokeApiPokemonDetailsResponse? response)
    {
        if (response is null
            || response.Id < 1
            || string.IsNullOrWhiteSpace(response.Name)
            || response.Types is null
            || response.Abilities is null
            || response.Stats is null)
        {
            throw new InvalidExternalResponseException(
                "PokéAPI returned an incomplete details response.");
        }

        var types = response.Types.Select(type =>
        {
            if (type.Slot < 1 || string.IsNullOrWhiteSpace(type.Type?.Name))
            {
                throw new InvalidExternalResponseException("PokéAPI returned an invalid type.");
            }

            return new PokemonTypeSource(type.Type.Name, type.Slot);
        }).ToArray();

        var abilities = response.Abilities.Select(ability =>
        {
            if (ability.Slot < 1 || string.IsNullOrWhiteSpace(ability.Ability?.Name))
            {
                throw new InvalidExternalResponseException("PokéAPI returned an invalid ability.");
            }

            return new PokemonAbilitySource(
                ability.Ability.Name,
                ability.Slot,
                ability.IsHidden);
        }).ToArray();

        var stats = response.Stats.Select(stat =>
        {
            if (string.IsNullOrWhiteSpace(stat.Stat?.Name))
            {
                throw new InvalidExternalResponseException("PokéAPI returned an invalid stat.");
            }

            return new PokemonStatSource(stat.Stat.Name, stat.BaseStat);
        }).ToArray();

        return new PokemonDetailsSource(
            response.Id,
            response.Name,
            response.Height,
            response.Weight,
            types,
            abilities,
            stats);
    }
}
