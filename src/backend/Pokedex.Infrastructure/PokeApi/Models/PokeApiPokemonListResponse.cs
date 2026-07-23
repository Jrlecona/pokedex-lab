using System.Text.Json.Serialization;

namespace Pokedex.Infrastructure.PokeApi.Models;

internal sealed record PokeApiPokemonListResponse(
    [property: JsonPropertyName("count")] int Count,
    [property: JsonPropertyName("results")] IReadOnlyList<PokeApiNamedResource>? Results);

internal sealed record PokeApiNamedResource(
    [property: JsonPropertyName("name")] string? Name,
    [property: JsonPropertyName("url")] string? Url);
