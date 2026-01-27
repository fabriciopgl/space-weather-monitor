using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

namespace SpaceMonitor.WebApi.Configuration;

public static class RateLimitingConfiguration
{
    public const string PolicyName = "fixed";
    public const string AuthPolicyName = "auth";

    public static IServiceCollection AddRateLimitingConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        var permitLimit = configuration.GetValue("RateLimiting:PermitLimit", 100);
        var windowSeconds = configuration.GetValue("RateLimiting:WindowSeconds", 60);

        // Limites mais restritivos para endpoints de autenticação (anti brute-force)
        var authPermitLimit = configuration.GetValue("RateLimiting:AuthPermitLimit", 5);
        var authWindowSeconds = configuration.GetValue("RateLimiting:AuthWindowSeconds", 60);

        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            // Usar IP real do cliente (considerando X-Forwarded-For do ngrok)
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(httpContext =>
            {
                var clientIp = GetClientIp(httpContext);

                return RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: clientIp,
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = permitLimit,
                        Window = TimeSpan.FromSeconds(windowSeconds),
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        QueueLimit = 2
                    });
            });

            // Rate limiter específico para autenticação (mais restritivo)
            options.AddPolicy(AuthPolicyName, httpContext =>
            {
                var clientIp = GetClientIp(httpContext);

                return RateLimitPartition.GetFixedWindowLimiter(
                    partitionKey: clientIp,
                    factory: _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = authPermitLimit,
                        Window = TimeSpan.FromSeconds(authWindowSeconds),
                        QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
                        QueueLimit = 0 // Sem fila para auth - rejeita imediatamente
                    });
            });

            // Policy padrão para outros endpoints
            options.AddFixedWindowLimiter(PolicyName, limiterOptions =>
            {
                limiterOptions.PermitLimit = permitLimit;
                limiterOptions.Window = TimeSpan.FromSeconds(windowSeconds);
                limiterOptions.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
                limiterOptions.QueueLimit = 5;
            });

            options.OnRejected = async (context, token) =>
            {
                context.HttpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;

                var retryAfter = context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfterValue)
                    ? retryAfterValue.TotalSeconds
                    : windowSeconds;

                context.HttpContext.Response.Headers.RetryAfter = ((int)retryAfter).ToString();

                await context.HttpContext.Response.WriteAsJsonAsync(new
                {
                    error = "Too many requests. Please try again later.",
                    retryAfterSeconds = (int)retryAfter
                }, token);
            };
        });

        return services;
    }

    private static string GetClientIp(HttpContext context)
    {
        // Tenta pegar o IP real (considerando proxy/ngrok)
        var forwardedFor = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();
        if (!string.IsNullOrEmpty(forwardedFor))
            return forwardedFor.Split(',')[0].Trim();

        return context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
    }
}