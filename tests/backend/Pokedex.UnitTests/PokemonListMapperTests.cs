using Pokedex.Application.Pokemon;

namespace Pokedex.UnitTests;

/// <summary>Verifies stable Pokémon list mapping.</summary>
public sealed class PokemonListMapperTests
{
    /// <summary>Verifies resource identifiers are host-independent and tolerate trailing slashes.</summary>
    [Theory]
    [InlineData("https://pokeapi.co/api/v2/pokemon/25/", 25)]
    [InlineData("https://another.example/pokemon/150", 150)]
    public void ParseId_WithValidResourceUrl_ReturnsIdentifier(string url, int expected)
    {
        Assert.Equal(expected, PokemonListMapper.ParseId(url));
    }

    /// <summary>Verifies malformed resource URLs are rejected.</summary>
    [Theory]
    [InlineData("not-a-url")]
    [InlineData("https://example.test/pokemon/")]
    [InlineData("https://example.test/pokemon/zero/")]
    [InlineData("https://example.test/pokemon/0/")]
    public void ParseId_WithInvalidResourceUrl_ThrowsControlledFailure(string url)
    {
        Assert.Throws<InvalidExternalResponseException>(() => PokemonListMapper.ParseId(url));
    }

    /// <summary>Verifies canonical names become deterministic display names.</summary>
    [Theory]
    [InlineData("bulbasaur", "Bulbasaur")]
    [InlineData("mr-mime", "Mr Mime")]
    [InlineData("type-null", "Type Null")]
    public void FormatDisplayName_FormatsCanonicalNames(string name, string expected)
    {
        Assert.Equal(expected, PokemonListMapper.FormatDisplayName(name));
    }
}
