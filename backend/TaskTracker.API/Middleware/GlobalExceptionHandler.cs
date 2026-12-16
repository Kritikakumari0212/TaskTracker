
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;

namespace TaskTracker.API.Middleware;

public class GlobalExceptionHandler : IExceptionHandler
{
    private readonly ILogger<GlobalExceptionHandler> _logger;

    public GlobalExceptionHandler(
        ILogger<GlobalExceptionHandler> logger)
    {
        _logger = logger;
    }

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        _logger.LogError(
            exception,
            "An error occurred while processing the request.");

        var statusCode = StatusCodes.Status500InternalServerError;
        var message = "An unexpected error occurred.";

        if (exception is SqlException sqlException)
        {
            switch (sqlException.Number)
            {
                case 50001:
                case 50002:
                case 50003:
                case 50006:
                case 50007:
                case 50008:
                case 50009:
                case 50010:
                case 50012:
                case 50013:
                case 50015:
                    statusCode = StatusCodes.Status400BadRequest;
                    message = sqlException.Message;
                    break;

                case 50004:
                    statusCode = StatusCodes.Status400BadRequest;
                    message = sqlException.Message;
                    break;

                case 50011:
                case 50014:
                case 50016:
                    statusCode = StatusCodes.Status404NotFound;
                    message = sqlException.Message;
                    break;
            }
        }

        httpContext.Response.StatusCode = statusCode;

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = statusCode == 500
                ? "Internal Server Error"
                : "Request Failed",
            Detail = message
        };

        await httpContext.Response.WriteAsJsonAsync(
            problem,
            cancellationToken);

        return true;
    }
}
