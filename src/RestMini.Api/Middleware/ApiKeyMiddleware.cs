using Microsoft.Extensions.Options;
using RestMini.Application.Options;
using RestMini.Application.Security;

namespace RestMini.Api.Middleware;

public sealed class ApiKeyMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IApiKeyValidator _validator;
    private readonly ApiKeyOptions _options;
    private static readonly PathString HealthPath = new("/health");

    public ApiKeyMiddleware(RequestDelegate next, IApiKeyValidator validator, IOptions<ApiKeyOptions> options)
    {
        _next = next;
        _validator = validator;
        _options = options.Value;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (IsPublicEndpoint(context.Request.Path))
        {
            await _next(context);
            return;
        }

        if (!context.Request.Headers.TryGetValue(_options.HeaderName, out var headerValue) || !_validator.IsValid(headerValue.FirstOrDefault()))
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            await context.Response.WriteAsJsonAsync(new
            {
                Status = StatusCodes.Status401Unauthorized,
                Message = "API key is missing or invalid."
            });
            return;
        }

        await _next(context);
    }

    private static bool IsPublicEndpoint(PathString path)
    {
        return path.StartsWithSegments("/swagger", StringComparison.OrdinalIgnoreCase)
               || path.StartsWithSegments("/docs", StringComparison.OrdinalIgnoreCase)
               || path.StartsWithSegments(HealthPath);
    }
}
