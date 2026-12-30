using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Arithmetic.Api;

/// <summary>Turns argument exceptions into 400 Bad Request responses.</summary>
public class ArgumentExceptionHandler : IExceptionHandler
{
    private readonly ILogger<ArgumentExceptionHandler> _logger;

    public ArgumentExceptionHandler(ILogger<ArgumentExceptionHandler> logger)
    {
        ArgumentNullException.ThrowIfNull(logger);
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(httpContext);
        ArgumentNullException.ThrowIfNull(exception);

        if (exception is not ArgumentException)
        {
            return false;
        }

        _logger.LogWarning(exception, "Invalid request to {Path}", httpContext.Request.Path);

        httpContext.Response.StatusCode = StatusCodes.Status400BadRequest;
        await httpContext.Response.WriteAsJsonAsync(
            new ProblemDetails { Status = StatusCodes.Status400BadRequest, Title = "Invalid request", Detail = exception.Message },
            cancellationToken);

        return true;
    }
}
