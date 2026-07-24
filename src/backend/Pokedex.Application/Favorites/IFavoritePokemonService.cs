namespace Pokedex.Application.Favorites;

/// <summary>Defines persisted Pokémon favorite use cases.</summary>
public interface IFavoritePokemonService
{
    /// <summary>Gets all favorites in ascending Pokémon identifier order.</summary>
    Task<IReadOnlyList<FavoritePokemonDto>> GetAllAsync(CancellationToken cancellationToken);

    /// <summary>Gets one favorite by Pokémon identifier.</summary>
    Task<FavoritePokemonDto?> GetByPokemonIdAsync(
        int pokemonId,
        CancellationToken cancellationToken);

    /// <summary>Adds a favorite idempotently.</summary>
    Task<AddFavoritePokemonResult> AddAsync(
        AddFavoritePokemonRequest request,
        CancellationToken cancellationToken);

    /// <summary>Removes a favorite idempotently.</summary>
    Task RemoveAsync(int pokemonId, CancellationToken cancellationToken);
}

/// <summary>Contains the favorite and whether it was newly created.</summary>
public sealed record AddFavoritePokemonResult(
    FavoritePokemonDto Favorite,
    bool Created);
