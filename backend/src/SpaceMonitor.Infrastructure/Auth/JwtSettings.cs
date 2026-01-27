namespace SpaceMonitor.Infrastructure.Auth;

public class JwtSettings
{
    public const string SectionName = "Jwt";

    public string Secret { get; set; } = string.Empty;
    public string Issuer { get; set; } = "SpaceMonitor";
    public string Audience { get; set; } = "SpaceMonitorApp";
    public int ExpirationMinutes { get; set; } = 60;
}