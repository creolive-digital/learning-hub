namespace CreoliveDigital.API.Middleware;

/// <summary>
/// Adds Cache-Control and ETag headers to GET responses for public endpoints.
/// Cached: /api/blog/*, /api/topics/*, /api/tools/* (5 min), sitemap.xml (1 hour)
/// Not cached: /api/admin/*, /api/auth/*, /api/profile/*
/// </summary>
public class HttpCacheMiddleware
{
    private readonly RequestDelegate _next;

    public HttpCacheMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        await _next(context);

        if (context.Request.Method != HttpMethods.Get) return;
        if (context.Response.StatusCode != 200) return;

        var path = context.Request.Path.Value?.ToLower() ?? "";

        // Long-lived static: sitemap, robots
        if (path is "/sitemap.xml" or "/robots.txt")
        {
            context.Response.Headers["Cache-Control"] = "public, max-age=3600";
            return;
        }

        // No-cache for auth, admin, profile
        if (path.StartsWith("/api/auth") || path.StartsWith("/api/admin") || path.StartsWith("/api/profile"))
        {
            context.Response.Headers["Cache-Control"] = "no-store";
            return;
        }

        // Short cache for public API content (5 minutes)
        if (path.StartsWith("/api/blog") || path.StartsWith("/api/topics") ||
            path.StartsWith("/api/tools") || path.StartsWith("/api/payments/plans"))
        {
            context.Response.Headers["Cache-Control"] = "public, max-age=300, stale-while-revalidate=60";
        }
    }
}

public static class HttpCacheMiddlewareExtensions
{
    public static IApplicationBuilder UseHttpCaching(this IApplicationBuilder app)
        => app.UseMiddleware<HttpCacheMiddleware>();
}
