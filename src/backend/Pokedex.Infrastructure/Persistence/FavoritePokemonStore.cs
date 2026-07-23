using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Pokedex.Application.Favorites;
using Pokedex.Infrastructure.Persistence.Entities;

namespace Pokedex.Infrastructure.Persistence;

/// <summary>Persists Pokémon favorites with EF Core and SQLite.</summary>
public sealed class FavoritePokemonStore : IFavoritePokemonStore
{
    private const int SqliteConstraintError = 19;
    private readonly PokedexDbContext _dbContext;

    /// <summary>Initializes the favorite store.</summary>
    public FavoritePokemonStore(PokedexDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    /// <inheritdoc />
    public async Task<IReadOnlyList<FavoritePokemonRecord>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        return await _dbContext.FavoritePokemon
            .AsNoTracking()
            .OrderByDescending(favorite => favorite.CreatedAtUtc)
            .ThenBy(favorite => favorite.PokemonId)
            .Select(favorite => Map(favorite))
            .ToArrayAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<FavoritePokemonRecord?> GetByPokemonIdAsync(
        int pokemonId,
        CancellationToken cancellationToken)
    {
        return await _dbContext.FavoritePokemon
            .AsNoTracking()
            .Where(favorite => favorite.PokemonId == pokemonId)
            .Select(favorite => Map(favorite))
            .SingleOrDefaultAsync(cancellationToken);
    }

    /// <inheritdoc />
    public async Task<FavoritePokemonStoreAddResult> AddAsync(
        FavoritePokemonRecord favorite,
        CancellationToken cancellationToken)
    {
        var entity = new FavoritePokemonEntity
        {
            PokemonId = favorite.PokemonId,
            Name = favorite.Name,
            DisplayName = favorite.DisplayName,
            ImageUrl = favorite.ImageUrl,
            CreatedAtUtc = favorite.CreatedAtUtc,
        };
        _dbContext.FavoritePokemon.Add(entity);

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
            return new FavoritePokemonStoreAddResult(favorite, true);
        }
        catch (DbUpdateException exception)
            when (exception.InnerException is SqliteException
            {
                SqliteErrorCode: SqliteConstraintError,
            })
        {
            _dbContext.Entry(entity).State = EntityState.Detached;
            var existing = await GetByPokemonIdAsync(favorite.PokemonId, cancellationToken);
            if (existing is not null)
            {
                return new FavoritePokemonStoreAddResult(existing, false);
            }

            throw;
        }
    }

    /// <inheritdoc />
    public async Task RemoveAsync(int pokemonId, CancellationToken cancellationToken)
    {
        var favorite = await _dbContext.FavoritePokemon
            .SingleOrDefaultAsync(
                candidate => candidate.PokemonId == pokemonId,
                cancellationToken);
        if (favorite is null)
        {
            return;
        }

        _dbContext.FavoritePokemon.Remove(favorite);
        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    private static FavoritePokemonRecord Map(FavoritePokemonEntity favorite)
    {
        return new FavoritePokemonRecord(
            favorite.PokemonId,
            favorite.Name,
            favorite.DisplayName,
            favorite.ImageUrl,
            DateTime.SpecifyKind(favorite.CreatedAtUtc, DateTimeKind.Utc));
    }
}
