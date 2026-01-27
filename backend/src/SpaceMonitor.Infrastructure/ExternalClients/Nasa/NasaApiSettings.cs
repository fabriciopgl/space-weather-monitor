namespace SpaceMonitor.Infrastructure.ExternalClients.Nasa;

public class NasaApiSettings
{
    public const string SectionName = "NasaApi";

    public string BaseUrl { get; set; } = "https://api.nasa.gov";
    public string ApiKey { get; set; } = "DEMO_KEY";
}