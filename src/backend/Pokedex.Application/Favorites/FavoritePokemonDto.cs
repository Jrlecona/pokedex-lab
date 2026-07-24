namespace Pokedex.Application.Favorites;

/// <summary>Represents a persisted Pokémon favorite exposed by the public API.</summary>
public sealed record FavoritePokemonDto(
    int PokemonId,
    string Name,
    string DisplayName,
    string ImageUrl,
    DateTime CreatedAtUtc);
