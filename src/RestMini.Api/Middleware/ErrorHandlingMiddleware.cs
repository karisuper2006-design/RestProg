using System.Collections.Generic;
using System.Text.Json;
using RestMini.Application.Common.Exceptions;

namespace RestMini.Api.Middleware;

public sealed class ErrorHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ErrorHandlingMiddleware> _logger;

    public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ValidationException ex)
        {
            _logger.LogWarning(ex, "Validation error");
            context.Response.StatusCode = StatusCodes.Status400BadRequest;
            await WriteProblemAsync(context, ex.Message, context.Response.StatusCode, ex.Errors);
        }
        catch (NotFoundException ex)
        {
            _logger.LogWarning(ex, "Resource not found");
            context.Response.StatusCode = StatusCodes.Status404NotFound;
            await WriteProblemAsync(context, ex.Message, context.Response.StatusCode, null);
        }
        catch (ConflictException ex)
        {
            _logger.LogWarning(ex, "Conflict detected");
            context.Response.StatusCode = StatusCodes.Status409Conflict;
            await WriteProblemAsync(context, ex.Message, context.Response.StatusCode, null);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected server error");
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await WriteProblemAsync(context, "An unexpected error occurred.", context.Response.StatusCode, null);
        }
    }

    private static async Task WriteProblemAsync(HttpContext context, string message, int statusCode, IDictionary<string, string[]>? errors)
    {
        context.Response.ContentType = "application/json";
        var payload = new
        {
            Status = statusCode,
            Message = message,
            Errors = errors
        };
        await context.Response.WriteAsync(JsonSerializer.Serialize(payload));
    }
}

