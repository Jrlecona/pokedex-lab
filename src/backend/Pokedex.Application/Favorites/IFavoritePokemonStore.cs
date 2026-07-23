namespace Pokedex.Application.Favorites;

/// <summary>Defines focused persistence operations for Pokémon favorites.</summary>
public interface IFavoritePokemonStore
{
    /// <summary>Gets favorites ordered from most recently created to oldest.</summary>
    Task<IReadOnlyList<FavoritePokemonRecord>> GetAllAsync(CancellationToken cancellationToken);

    /// <summary>Gets a favorite by its stable Pokémon identifier.</summary>
    Task<FavoritePokemonRecord?> GetByPokemonIdAsync(
        int pokemonId,
        CancellationToken cancellationToken);

    /// <summary>Adds a favorite or returns the existing record after a uniqueness race.</summary>
    Task<FavoritePokemonStoreAddResult> AddAsync(
        FavoritePokemonRecord favorite,
        CancellationToken cancellationToken);

    /// <summary>Removes a favorite when it exists.</summary>
    Task RemoveAsync(int pokemonId, CancellationToken cancellationToken);
}
