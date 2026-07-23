using Pokedex.Application.Pokemon;

namespace Pokedex.UnitTests;

/// <summary>Verifies Pokémon details validation and stable mapping.</summary>
public sealed class PokemonDetailsMapperTests
{
    /// <summary>Verifies name and numeric identifier normalization.</summary>
    [Theory]
    [InlineData("PIKACHU", "pikachu")]
    [InlineData(" mr-mime ", "mr-mime")]
    [InlineData("25", "25")]
    public void Normalize_WithValidIdentifier_ReturnsCanonicalValue(string value, string expected)
    {
        Assert.Equal(expected, PokemonIdentifier.Normalize(value));
    }

    /// <summary>Verifies malformed route values are rejected.</summary>
    [Theory]
    [InlineData("")]
    [InlineData("0")]
    [InlineData("-1")]
    [InlineData("mr mime")]
    [InlineData("name/path")]
    [InlineData("pikachu?other=true")]
    public void Normalize_WithInvalidIdentifier_ThrowsValidationFailure(string value)
    {
        Assert.Throws<InvalidPokemonIdentifierException>(() => PokemonIdentifier.Normalize(value));
    }

    /// <summary>Verifies types, abilities, measurements, artwork, and named stats.</summary>
    [Fact]
    public void Map_WithCompleteSource_ReturnsStableDetails()
    {
        var source = CreateSource(
            types:
            [
                new PokemonTypeSource("poison", 2),
                new PokemonTypeSource("grass", 1),
            ],
            abilities:
            [
                new PokemonAbilitySource("chlorophyll", 3, true),
                new PokemonAbilitySource("overgrow", 1, false),
            ]);

        var result = PokemonDetailsMapper.Map(source);

        Assert.Equal("Bulbasaur", result.DisplayName);
        Assert.Equal(0.7m, result.Height.Metres);
        Assert.Equal(6.9m, result.Weight.Kilograms);
        Assert.Equal(["grass", "poison"], result.Types.Select(type => type.Name));
        Assert.Equal(["Overgrow", "Chlorophyll"], result.Abilities.Select(ability => ability.DisplayName));
        Assert.True(result.Abilities[1].IsHidden);
        Assert.Equal(45, result.Stats.Hp);
        Assert.Equal(65, result.Stats.SpecialAttack);
        Assert.EndsWith("/1.png", result.ImageUrl, StringComparison.Ordinal);
    }

    /// <summary>Verifies stat mapping is independent of source array order.</summary>
    [Fact]
    public void MapStats_WithShuffledStats_MapsCanonicalNames()
    {
        var result = PokemonDetailsMapper.MapStats(CreateStats().Reverse().ToArray());

        Assert.Equal(new PokemonStatsDto(45, 49, 49, 65, 65, 45), result);
    }

    /// <summary>Verifies missing and duplicate required stats are controlled failures.</summary>
    [Fact]
    public void MapStats_WithMissingOrDuplicateRequiredStat_ThrowsControlledFailure()
    {
        Assert.Throws<InvalidExternalResponseException>(
            () => PokemonDetailsMapper.MapStats(CreateStats()[1..]));
        Assert.Throws<InvalidExternalResponseException>(
            () => PokemonDetailsMapper.MapStats([.. CreateStats(), new("hp", 99)]));
    }

    internal static PokemonDetailsSource CreateSource(
        IReadOnlyList<PokemonTypeSource>? types = null,
        IReadOnlyList<PokemonAbilitySource>? abilities = null)
    {
        return new PokemonDetailsSource(
            1,
            "bulbasaur",
            7,
            69,
            types ?? [new PokemonTypeSource("grass", 1)],
            abilities ?? [new PokemonAbilitySource("overgrow", 1, false)],
            CreateStats());
    }

    private static PokemonStatSource[] CreateStats()
    {
        return
        [
            new("hp", 45),
            new("attack", 49),
            new("defense", 49),
            new("special-attack", 65),
            new("special-defense", 65),
            new("speed", 45),
        ];
    }
}
