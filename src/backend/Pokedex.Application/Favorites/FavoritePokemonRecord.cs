namespace Pokedex.Application.Favorites;

/// <summary>Represents favorite data at the application persistence boundary.</summary>
public sealed record FavoritePokemonRecord(
    int PokemonId,
    string Name,
    string DisplayName,
    string ImageUrl,
    DateTime CreatedAtUtc);

/// <summary>Reports whether a persistence operation created a new favorite.</summary>
public sealed record FavoritePokemonStoreAddResult(
    FavoritePokemonRecord Favorite,
    bool Created);
