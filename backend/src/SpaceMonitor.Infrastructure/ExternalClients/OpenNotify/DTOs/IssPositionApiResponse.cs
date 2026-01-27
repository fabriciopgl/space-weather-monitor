using System.Text.Json.Serialization;

namespace SpaceMonitor.Infrastructure.ExternalClients.OpenNotify.Dtos;

public class IssPositionApiResponse
{
    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;

    [JsonPropertyName("timestamp")]
    public long Timestamp { get; set; }

    [JsonPropertyName("iss_position")]
    public IssPosition IssPosition { get; set; } = new();
}

public class IssPosition
{
    [JsonPropertyName("latitude")]
    public string Latitude { get; set; } = "0";

    [JsonPropertyName("longitude")]
    public string Longitude { get; set; } = "0";
}
