using System.Text.Json.Serialization;

namespace SpaceMonitor.Infrastructure.ExternalClients.Nasa.Dtos;

public class SolarFlareApiResponse
{
    [JsonPropertyName("flrID")]
    public string FlrId { get; set; } = string.Empty;

    [JsonPropertyName("beginTime")]
    public string BeginTime { get; set; } = string.Empty;

    [JsonPropertyName("peakTime")]
    public string? PeakTime { get; set; }

    [JsonPropertyName("endTime")]
    public string? EndTime { get; set; }

    [JsonPropertyName("classType")]
    public string ClassType { get; set; } = string.Empty;

    [JsonPropertyName("sourceLocation")]
    public string? SourceLocation { get; set; }

    [JsonPropertyName("activeRegionNum")]
    public int? ActiveRegionNum { get; set; }

    [JsonPropertyName("note")]
    public string? Note { get; set; }

    [JsonPropertyName("link")]
    public string? Link { get; set; }
}

public class CmeApiResponse
{
    [JsonPropertyName("activityID")]
    public string ActivityId { get; set; } = string.Empty;

    [JsonPropertyName("startTime")]
    public string StartTime { get; set; } = string.Empty;

    [JsonPropertyName("sourceLocation")]
    public string? SourceLocation { get; set; }

    [JsonPropertyName("activeRegionNum")]
    public int? ActiveRegionNum { get; set; }

    [JsonPropertyName("note")]
    public string? Note { get; set; }

    [JsonPropertyName("link")]
    public string? Link { get; set; }

    [JsonPropertyName("cmeAnalyses")]
    public List<CmeAnalysis>? CmeAnalyses { get; set; }
}

public class CmeAnalysis
{
    [JsonPropertyName("speed")]
    public double? Speed { get; set; }

    [JsonPropertyName("halfAngle")]
    public double? HalfAngle { get; set; }

    [JsonPropertyName("latitude")]
    public double? Latitude { get; set; }

    [JsonPropertyName("longitude")]
    public double? Longitude { get; set; }
}
