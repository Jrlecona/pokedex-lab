namespace Pokedex.Application.Favorites;

/// <summary>Contains the stable Pokémon snapshot required to add a favorite.</summary>
public sealed record AddFavoritePokemonRequest(
    int PokemonId,
    string? Name,
    string? DisplayName,
    string? ImageUrl);
