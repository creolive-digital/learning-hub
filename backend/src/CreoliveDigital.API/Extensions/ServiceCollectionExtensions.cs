using CreoliveDigital.Application.Interfaces;
using CreoliveDigital.Infrastructure.Services;
using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

namespace CreoliveDigital.API.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Auth
        services.AddScoped<IAuthService, AuthService>();
        // Topic/Lesson services
        services.AddScoped<ITopicService, TopicService>();
        services.AddScoped<ILessonService, LessonService>();
        // Blog services
        services.AddScoped<IBlogService, BlogService>();
        // Comment services
        services.AddScoped<ICommentService, CommentService>();
        // Tool services
        services.AddScoped<IToolService, ToolService>();
        // Profile services
        services.AddScoped<IProfileService, ProfileService>();
        // Admin services
        services.AddScoped<IAdminService, AdminService>();
        // Contributor services
        services.AddScoped<IContributorService, ContributorService>();
        // Payment services
        services.AddScoped<IPaymentService, PaymentService>();
        return services;
    }

    public static IServiceCollection AddApiRateLimiting(this IServiceCollection services)
    {
        services.AddRateLimiter(options =>
        {
            // Auth endpoints: 10 requests per minute per IP
            options.AddFixedWindowLimiter("auth", limiterOptions =>
            {
                limiterOptions.PermitLimit = 10;
                limiterOptions.Window = TimeSpan.FromMinutes(1);
                limiterOptions.QueueLimit = 0;
            });

            // Global: 200 requests per minute per IP
            options.AddFixedWindowLimiter("global", limiterOptions =>
            {
                limiterOptions.PermitLimit = 200;
                limiterOptions.Window = TimeSpan.FromMinutes(1);
                limiterOptions.QueueLimit = 0;
            });

            options.OnRejected = async (context, _) =>
            {
                context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;
                await context.HttpContext.Response.WriteAsJsonAsync(new
                {
                    status = 429,
                    message = "Too many requests. Please slow down."
                });
            };
        });

        return services;
    }

    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Email service
        services.AddScoped<IEmailService, EmailService>();

        // Redis Caching — enabled when Redis:ConnectionString is configured
        var redisConn = configuration["Redis:ConnectionString"];
        if (!string.IsNullOrEmpty(redisConn))
        {
            services.AddStackExchangeRedisCache(opts => opts.Configuration = redisConn);
            services.AddScoped<ICacheService, RedisCacheService>();
        }
        else
        {
            services.AddMemoryCache();
            services.AddScoped<ICacheService, MemoryCacheService>();
        }

        return services;
    }
}
