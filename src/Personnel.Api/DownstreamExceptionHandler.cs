using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Personnel.Api;

/// <summary>Reports an unreachable (502) or slow (504) microservice instead of a generic 500.</summary>
public class DownstreamExceptionHandler(
    IProblemDetailsService problemDetails,
    ILogger<DownstreamExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        int status;
        if (exception is HttpRequestException)
        {
            status = StatusCodes.Status502BadGateway;
        }
        else if (exception is TaskCanceledException && !context.RequestAborted.IsCancellationRequested)
        {
            status = StatusCodes.Status504GatewayTimeout;
        }
        else
        {
            return false;
        }

        logger.LogError(exception, "Call to the Personnel service failed");
        context.Response.StatusCode = status;

        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            ProblemDetails = new ProblemDetails
            {
                Status = status,
                Title = "Personnel service unavailable",
                Detail = "The Personnel service did not respond. Try again shortly."
            }
        });
    }
}
