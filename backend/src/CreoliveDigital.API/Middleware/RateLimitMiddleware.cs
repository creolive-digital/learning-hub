using System.Collections.Concurrent;

namespace CreoliveDigital.API.Middleware;

/// <summary>
/// Simple in-memory rate limiter.
/// For production: use ASP.NET Core's built-in rate limiting (Microsoft.AspNetCore.RateLimiting).
/// </summary>
public class RateLimitMiddleware
{
    private readonly RequestDelegate _next;
    private readonly int _maxRequests;
    private readonly TimeSpan _window;
    private static readonly ConcurrentDictionary<string, (int count, DateTime reset)> _counters = new();

    public RateLimitMiddleware(RequestDelegate next, int maxRequests = 100, int windowSeconds = 60)
    {
        _next = next;
        _maxRequests = maxRequests;
        _window = TimeSpan.FromSeconds(windowSeconds);
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Only rate-limit auth endpoints
        if (!context.Request.Path.StartsWithSegments("/api/auth"))
        {
            await _next(context);
            return;
        }

        var key = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var now = DateTime.UtcNow;

        var entry = _counters.GetOrAdd(key, _ => (0, now.Add(_window)));

        if (now > entry.reset)
            entry = (0, now.Add(_window));

        entry.count++;
        _counters[key] = entry;

        if (entry.count > _maxRequests)
        {
            context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
            context.Response.Headers["Retry-After"] = ((int)(entry.reset - now).TotalSeconds).ToString();
            await context.Response.WriteAsJsonAsync(new { status = 429, message = "Too many requests. Please try again later." });
            return;
        }

        await _next(context);
    }
}
