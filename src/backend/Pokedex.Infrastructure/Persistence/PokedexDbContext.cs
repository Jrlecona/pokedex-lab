using Microsoft.EntityFrameworkCore;
using Pokedex.Infrastructure.Persistence.Entities;

namespace Pokedex.Infrastructure.Persistence;

/// <summary>Provides the EF Core persistence boundary for Pokedex Lab.</summary>
public sealed class PokedexDbContext : DbContext
{
    /// <summary>Initializes the database context.</summary>
    public PokedexDbContext(DbContextOptions<PokedexDbContext> options)
        : base(options)
    {
    }

    /// <summary>Gets the persisted Pokémon favorites.</summary>
    public DbSet<FavoritePokemonEntity> FavoritePokemon => Set<FavoritePokemonEntity>();

    /// <inheritdoc />
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PokedexDbContext).Assembly);
    }
}
