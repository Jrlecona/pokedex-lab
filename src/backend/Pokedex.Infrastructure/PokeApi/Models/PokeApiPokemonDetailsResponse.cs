using System.Text.Json.Serialization;

namespace Pokedex.Infrastructure.PokeApi.Models;

internal sealed record PokeApiPokemonDetailsResponse(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("name")] string? Name,
    [property: JsonPropertyName("height")] int Height,
    [property: JsonPropertyName("weight")] int Weight,
    [property: JsonPropertyName("types")] IReadOnlyList<PokeApiPokemonType>? Types,
    [property: JsonPropertyName("abilities")] IReadOnlyList<PokeApiPokemonAbility>? Abilities,
    [property: JsonPropertyName("stats")] IReadOnlyList<PokeApiPokemonStat>? Stats);

internal sealed record PokeApiPokemonType(
    [property: JsonPropertyName("slot")] int Slot,
    [property: JsonPropertyName("type")] PokeApiNamedValue? Type);

internal sealed record PokeApiPokemonAbility(
    [property: JsonPropertyName("slot")] int Slot,
    [property: JsonPropertyName("is_hidden")] bool IsHidden,
    [property: JsonPropertyName("ability")] PokeApiNamedValue? Ability);

internal sealed record PokeApiPokemonStat(
    [property: JsonPropertyName("base_stat")] int BaseStat,
    [property: JsonPropertyName("stat")] PokeApiNamedValue? Stat);

internal sealed record PokeApiNamedValue(
    [property: JsonPropertyName("name")] string? Name);
