using Microsoft.AspNetCore.Mvc;

namespace Personnel.Api.Clients;

/// <summary>Returns the microservice's status code and JSON body to the caller unchanged.</summary>
public sealed class RelayResult(int statusCode, string? contentType, byte[] body, string? location) : IActionResult
{
    public async Task ExecuteResultAsync(ActionContext context)
    {
        var response = context.HttpContext.Response;
        response.StatusCode = statusCode;

        if (location is not null)
        {
            response.Headers.Location = location;
        }

        if (body.Length > 0)
        {
            response.ContentType = contentType;
            await response.Body.WriteAsync(body, context.HttpContext.RequestAborted);
        }
    }
}
