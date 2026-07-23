using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Pokedex.Application.Favorites;
using Pokedex.Application.Pokemon;
using Pokedex.Infrastructure.Configuration;
using Pokedex.Infrastructure.Persistence;
using Pokedex.Infrastructure.PokeApi;

namespace Pokedex.Infrastructure;

/// <summary>Registers infrastructure integrations.</summary>
public static class DependencyInjection
{
    /// <summary>Adds infrastructure services to the service collection.</summary>
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("PokedexDatabase");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "ConnectionStrings:PokedexDatabase must be configured.");
        }

        services.AddDbContext<PokedexDbContext>(
            options => options.UseSqlite(connectionString));
        services.AddScoped<IFavoritePokemonStore, FavoritePokemonStore>();

        services
            .AddOptions<PokeApiOptions>()
            .Bind(configuration.GetSection(PokeApiOptions.SectionName))
            .Validate(
                options => PokeApiOptions.IsValidBaseUrl(options.BaseUrl),
                $"{PokeApiOptions.SectionName}:BaseUrl must be an absolute HTTP or HTTPS URI.")
            .Validate(
                options => PokeApiOptions.IsValidTimeout(options.TimeoutSeconds),
                $"{PokeApiOptions.SectionName}:TimeoutSeconds must be between "
                    + $"{PokeApiOptions.MinimumTimeoutSeconds} and {PokeApiOptions.MaximumTimeoutSeconds}.")
            .ValidateOnStart();

        services.AddMemoryCache();
        services.AddHttpClient<IPokeApiClient, PokeApiClient>((serviceProvider, client) =>
        {
            var options = serviceProvider.GetRequiredService<IOptions<PokeApiOptions>>().Value;
            client.BaseAddress = new Uri(options.BaseUrl, UriKind.Absolute);
            client.Timeout = TimeSpan.FromSeconds(options.TimeoutSeconds);
        });

        return services;
    }
}
