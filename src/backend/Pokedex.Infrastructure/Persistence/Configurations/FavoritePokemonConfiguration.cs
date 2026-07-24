using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Pokedex.Application.Favorites;
using Pokedex.Infrastructure.Persistence.Entities;

namespace Pokedex.Infrastructure.Persistence.Configurations;

/// <summary>Configures persisted Pokémon favorites for SQLite.</summary>
public sealed class FavoritePokemonConfiguration : IEntityTypeConfiguration<FavoritePokemonEntity>
{
    /// <inheritdoc />
    public void Configure(EntityTypeBuilder<FavoritePokemonEntity> builder)
    {
        builder.ToTable("FavoritePokemon");
        builder.HasKey(favorite => favorite.Id);
        builder.HasIndex(favorite => favorite.PokemonId).IsUnique();

        builder.Property(favorite => favorite.PokemonId).IsRequired();
        builder.Property(favorite => favorite.Name)
            .HasMaxLength(FavoritePokemonInput.MaximumNameLength)
            .IsRequired();
        builder.Property(favorite => favorite.DisplayName)
            .HasMaxLength(FavoritePokemonInput.MaximumDisplayNameLength)
            .IsRequired();
        builder.Property(favorite => favorite.ImageUrl)
            .HasMaxLength(FavoritePokemonInput.MaximumImageUrlLength)
            .IsRequired();
        builder.Property(favorite => favorite.CreatedAtUtc).IsRequired();
    }
}
