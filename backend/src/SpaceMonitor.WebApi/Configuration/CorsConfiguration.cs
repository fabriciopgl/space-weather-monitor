namespace SpaceMonitor.WebApi.Configuration;

public static class CorsConfiguration
{
    public const string PolicyName = "SpaceMonitorCors";

    public static IServiceCollection AddCorsConfiguration(this IServiceCollection services, IConfiguration configuration)
    {
        var allowedOrigins = configuration
            .GetSection("Cors:AllowedOrigins")
            .Get<string[]>() ?? ["http://localhost:3000", "http://localhost:5173"];

        var validOrigins = allowedOrigins
            .Where(o => !string.IsNullOrWhiteSpace(o) && !o.Contains("your-ngrok-url"))
            .ToArray();

        services.AddCors(options =>
        {
            options.AddPolicy(PolicyName, policy =>
            {
                policy
                    .WithOrigins(validOrigins)
                    .AllowAnyMethod()
                    .AllowAnyHeader()
                    .AllowCredentials();
            });
        });

        return services;
    }
}
