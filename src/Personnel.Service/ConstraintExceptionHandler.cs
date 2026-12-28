using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;

namespace Personnel.Service;

/// <summary>
/// Two concurrent requests can both pass the controller checks. The database
/// constraints still hold, and this turns the resulting error into a 409.
/// </summary>
public class ConstraintExceptionHandler(IProblemDetailsService problemDetails) : IExceptionHandler
{
    private const int SqliteConstraintError = 19;

    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        if (exception is not DbUpdateException { InnerException: SqliteException { SqliteErrorCode: SqliteConstraintError } })
        {
            return false;
        }

        context.Response.StatusCode = StatusCodes.Status409Conflict;
        return await problemDetails.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = context,
            ProblemDetails = new ProblemDetails
            {
                Status = StatusCodes.Status409Conflict,
                Title = "Conflict",
                Detail = "The change conflicts with existing data."
            }
        });
    }
}
