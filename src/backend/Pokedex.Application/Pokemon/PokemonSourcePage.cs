namespace Pokedex.Application.Pokemon;

/// <summary>Represents the integration-neutral data required by the Pokémon list use case.</summary>
public sealed record PokemonSourcePage(
    int TotalCount,
    IReadOnlyList<PokemonSourceResource> Items);

/// <summary>Represents the minimum source data required to map one Pokémon.</summary>
public sealed record PokemonSourceResource(string Name, string ResourceUrl);
