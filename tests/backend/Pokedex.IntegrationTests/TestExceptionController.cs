using Microsoft.AspNetCore.Mvc;

namespace Pokedex.IntegrationTests;

/// <summary>
/// Provides a deterministic failure endpoint only when the test assembly is added to MVC.
/// </summary>
[ApiController]
[Route("__tests/failure")]
public sealed class TestExceptionController : ControllerBase
{
    /// <summary>
    /// Throws an exception containing a message that must never reach the response.
    /// </summary>
    /// <returns>This action never returns.</returns>
    [HttpGet]
    public IActionResult Get()
    {
        throw new InvalidOperationException("Sensitive integration-test exception.");
    }
}
