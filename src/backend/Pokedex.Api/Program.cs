using System.Diagnostics;
using System.Text.Json;
using Microsoft.AspNetCore.HttpLogging;
using Pokedex.Api.ErrorHandling;
using Pokedex.Infrastructure.Configuration;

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

builder.Services
    .AddOptions<PokeApiOptions>()
    .Bind(builder.Configuration.GetSection(PokeApiOptions.SectionName))
    .Validate(
        options => PokeApiOptions.IsValidBaseUrl(options.BaseUrl),
        $"{PokeApiOptions.SectionName}:BaseUrl must be an absolute HTTP or HTTPS URI.")
    .Validate(
        options => PokeApiOptions.IsValidTimeout(options.TimeoutSeconds),
        $"{PokeApiOptions.SectionName}:TimeoutSeconds must be between "
            + $"{PokeApiOptions.MinimumTimeoutSeconds} and {PokeApiOptions.MaximumTimeoutSeconds}.")
    .ValidateOnStart();

var app = builder.Build();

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
