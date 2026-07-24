namespace Pokedex.Application.Favorites;

/// <summary>Implements persisted Pokémon favorite use cases.</summary>
public sealed class FavoritePokemonService : IFavoritePokemonService
{
    private readonly IFavoritePokemonStore _store;
    private readonly TimeProvider _timeProvider;

    /// <summary>Initializes the favorites service.</summary>
    public FavoritePokemonService(IFavoritePokemonStore store, TimeProvider timeProvider)
    {
        _store = store;
        _timeProvider = timeProvider;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<FavoritePokemonDto>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        var favorites = await _store.GetAllAsync(cancellationToken);
        return favorites.Select(Map).ToArray();
    }

    /// <inheritdoc />
    public async Task<FavoritePokemonDto?> GetByPokemonIdAsync(
        int pokemonId,
        CancellationToken cancellationToken)
    {
        FavoritePokemonInput.ValidatePokemonId(pokemonId);
        var favorite = await _store.GetByPokemonIdAsync(pokemonId, cancellationToken);
        return favorite is null ? null : Map(favorite);
    }

    /// <inheritdoc />
    public async Task<AddFavoritePokemonResult> AddAsync(
        AddFavoritePokemonRequest request,
        CancellationToken cancellationToken)
    {
        var candidate = FavoritePokemonInput.Normalize(
            request,
            _timeProvider.GetUtcNow().UtcDateTime);
        var existing = await _store.GetByPokemonIdAsync(candidate.PokemonId, cancellationToken);
        if (existing is not null)
        {
            return new AddFavoritePokemonResult(Map(existing), false);
        }

        var result = await _store.AddAsync(candidate, cancellationToken);
        return new AddFavoritePokemonResult(Map(result.Favorite), result.Created);
    }

    /// <inheritdoc />
    public async Task RemoveAsync(int pokemonId, CancellationToken cancellationToken)
    {
        FavoritePokemonInput.ValidatePokemonId(pokemonId);
        await _store.RemoveAsync(pokemonId, cancellationToken);
    }

    private static FavoritePokemonDto Map(FavoritePokemonRecord favorite)
    {
        return new FavoritePokemonDto(
            favorite.PokemonId,
            favorite.Name,
            favorite.DisplayName,
            favorite.ImageUrl,
            favorite.CreatedAtUtc);
    }
}
