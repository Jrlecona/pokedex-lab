namespace Pokedex.Application.Pokemon;

/// <summary>Represents stable public Pokémon details.</summary>
public sealed record PokemonDetailsDto(
    int Id,
    string Name,
    string DisplayName,
    PokemonHeightDto Height,
    PokemonWeightDto Weight,
    string ImageUrl,
    IReadOnlyList<PokemonTypeDto> Types,
    IReadOnlyList<PokemonAbilityDto> Abilities,
    PokemonStatsDto Stats);

/// <summary>Represents Pokémon height in source and user-facing metric units.</summary>
public sealed record PokemonHeightDto(int Decimetres, decimal Metres);

/// <summary>Represents Pokémon weight in source and user-facing metric units.</summary>
public sealed record PokemonWeightDto(int Hectograms, decimal Kilograms);

/// <summary>Represents one ordered Pokémon type.</summary>
public sealed record PokemonTypeDto(string Name, int Slot);

/// <summary>Represents one ordered Pokémon ability.</summary>
public sealed record PokemonAbilityDto(string Name, string DisplayName, bool IsHidden);

/// <summary>Represents the six required Pokémon base stats.</summary>
public sealed record PokemonStatsDto(
    int Hp,
    int Attack,
    int Defense,
    int SpecialAttack,
    int SpecialDefense,
    int Speed);
