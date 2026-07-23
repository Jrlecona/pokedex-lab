using System.Diagnostics;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Pokedex.Api.ErrorHandling;

internal sealed class GlobalExceptionHandler : IExceptionHandler
{
    private const string ProblemType = "https://pokedex-lab.example/problems/internal-server-error";
    private const string ProblemTitle = "An unexpected error occurred.";
    private const string ProblemDetail = "The request could not be completed.";

    private readonly ILogger<GlobalExceptionHandler> _logger;
    private readonly IProblemDetailsService _problemDetailsService;

    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger,
        IProblemDetailsService problemDetailsService)
    {
        _logger = logger;
        _problemDetailsService = problemDetailsService;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested || httpContext.RequestAborted.IsCancellationRequested)
        {
            return false;
        }

        var traceId = Activity.Current?.Id ?? httpContext.TraceIdentifier;

        _logger.LogError(
            exception,
            "Unhandled exception for {RequestPath}. Trace identifier: {TraceId}",
            httpContext.Request.Path,
            traceId);

        httpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;

        return await _problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = new ProblemDetails
            {
                Type = ProblemType,
                Title = ProblemTitle,
                Status = StatusCodes.Status500InternalServerError,
                Detail = ProblemDetail,
                Instance = httpContext.Request.Path,
            },
        });
    }
}
