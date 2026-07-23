namespace Pokedex.Application.Pokemon;

/// <summary>Maps source details into the stable public contract.</summary>
public static class PokemonDetailsMapper
{
    private static readonly string[] RequiredStats =
    [
        "hp",
        "attack",
        "defense",
        "special-attack",
        "special-defense",
        "speed",
    ];

    /// <summary>Maps and validates all required Pokémon details.</summary>
    public static PokemonDetailsDto Map(PokemonDetailsSource source)
    {
        ArgumentNullException.ThrowIfNull(source);
        if (source.Id < 1
            || string.IsNullOrWhiteSpace(source.Name)
            || source.HeightDecimetres < 0
            || source.WeightHectograms < 0)
        {
            throw new InvalidExternalResponseException("PokéAPI returned invalid Pokémon details.");
        }

        var stats = MapStats(source.Stats);
        var types = source.Types
            .OrderBy(type => type.Slot)
            .Select(type => new PokemonTypeDto(RequireName(type.Name, "type"), type.Slot))
            .ToArray();
        var abilities = source.Abilities
            .OrderBy(ability => ability.Slot)
            .Select(ability =>
            {
                var name = RequireName(ability.Name, "ability");
                return new PokemonAbilityDto(
                    name,
                    PokemonListMapper.FormatDisplayName(name),
                    ability.IsHidden);
            })
            .ToArray();

        return new PokemonDetailsDto(
            source.Id,
            source.Name,
            PokemonListMapper.FormatDisplayName(source.Name),
            new PokemonHeightDto(source.HeightDecimetres, source.HeightDecimetres / 10m),
            new PokemonWeightDto(source.WeightHectograms, source.WeightHectograms / 10m),
            PokemonListMapper.CreateArtworkUrl(source.Id),
            types,
            abilities,
            stats);
    }

    /// <summary>Maps base stats by canonical name rather than source position.</summary>
    public static PokemonStatsDto MapStats(IReadOnlyList<PokemonStatSource> sourceStats)
    {
        ArgumentNullException.ThrowIfNull(sourceStats);
        var stats = new Dictionary<string, int>(StringComparer.Ordinal);

        foreach (var stat in sourceStats)
        {
            if (!RequiredStats.Contains(stat.Name, StringComparer.Ordinal))
            {
                continue;
            }

            if (stat.BaseValue < 0 || !stats.TryAdd(stat.Name, stat.BaseValue))
            {
                throw new InvalidExternalResponseException(
                    "PokéAPI returned invalid or duplicate required stats.");
            }
        }

        if (RequiredStats.Any(stat => !stats.ContainsKey(stat)))
        {
            throw new InvalidExternalResponseException("PokéAPI omitted required stats.");
        }

        return new PokemonStatsDto(
            stats["hp"],
            stats["attack"],
            stats["defense"],
            stats["special-attack"],
            stats["special-defense"],
            stats["speed"]);
    }

    private static string RequireName(string value, string field)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            throw new InvalidExternalResponseException($"PokéAPI returned an invalid {field} name.");
        }

        return value;
    }
}
