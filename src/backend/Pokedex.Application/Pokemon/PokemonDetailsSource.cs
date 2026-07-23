namespace Pokedex.Application.Pokemon;

/// <summary>Represents integration-neutral source data required for Pokémon details.</summary>
public sealed record PokemonDetailsSource(
    int Id,
    string Name,
    int HeightDecimetres,
    int WeightHectograms,
    IReadOnlyList<PokemonTypeSource> Types,
    IReadOnlyList<PokemonAbilitySource> Abilities,
    IReadOnlyList<PokemonStatSource> Stats);

/// <summary>Represents source type data.</summary>
public sealed record PokemonTypeSource(string Name, int Slot);

/// <summary>Represents source ability data.</summary>
public sealed record PokemonAbilitySource(string Name, int Slot, bool IsHidden);

/// <summary>Represents source stat data.</summary>
public sealed record PokemonStatSource(string Name, int BaseValue);
