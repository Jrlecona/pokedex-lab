using System.Diagnostics;
using System.Text.Json;
using Microsoft.AspNetCore.HttpLogging;
using Microsoft.EntityFrameworkCore;
using Pokedex.Api.ErrorHandling;
using Pokedex.Application.Favorites;
using Pokedex.Application.Pokemon;
using Pokedex.Infrastructure;
using Pokedex.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
    });

builder.Services.AddProblemDetails(options =>
{
    options.CustomizeProblemDetails = context =>
    {
        var traceId = Activity.Current?.Id ?? context.HttpContext.TraceIdentifier;
        context.ProblemDetails.Extensions["traceId"] = traceId;
    };
});

builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddHttpLogging(options =>
{
    options.LoggingFields =
        HttpLoggingFields.RequestMethod
        | HttpLoggingFields.RequestPath
        | HttpLoggingFields.ResponseStatusCode
        | HttpLoggingFields.Duration;
});

builder.Services.AddOpenApi(options =>
{
    options.AddDocumentTransformer((document, _, _) =>
    {
        document.Info.Title = "Pokedex API";
        document.Info.Version = "v1";
        return Task.CompletedTask;
    });
});

builder.Services.AddHealthChecks();
builder.Services.AddScoped<IPokemonListService, PokemonListService>();
builder.Services.AddScoped<IPokemonDetailsService, PokemonDetailsService>();
builder.Services.AddScoped<IPokemonSearchService, PokemonSearchService>();
builder.Services.AddScoped<IFavoritePokemonService, FavoritePokemonService>();
builder.Services.AddSingleton(TimeProvider.System);
builder.Services.AddInfrastructure(builder.Configuration);

var app = builder.Build();

if (args is ["--migrate"])
{
    await using var scope = app.Services.CreateAsyncScope();
    var dbContext = scope.ServiceProvider.GetRequiredService<PokedexDbContext>();
    await dbContext.Database.MigrateAsync();
    return;
}

app.UseExceptionHandler();
app.UseHttpLogging();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();

    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Pokedex API v1");
    });
}

app.UseHttpsRedirection();

app.MapControllers();
app.MapHealthChecks("/health");

app.Run();

/// <summary>
/// Provides an entry point that can be discovered by the integration test host.
/// </summary>
public partial class Program;
