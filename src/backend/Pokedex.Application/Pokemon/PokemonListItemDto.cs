namespace Pokedex.Application.Pokemon;

/// <summary>Represents a Pokémon in the public list contract.</summary>
public sealed record PokemonListItemDto(int Id, string Name, string DisplayName, string ImageUrl);
