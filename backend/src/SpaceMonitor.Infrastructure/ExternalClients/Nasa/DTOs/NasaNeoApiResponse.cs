using System.Text.Json.Serialization;

namespace SpaceMonitor.Infrastructure.ExternalClients.Nasa.Dtos;

public class NasaNeoFeedResponse
{
    [JsonPropertyName("element_count")]
    public int ElementCount { get; set; }

    [JsonPropertyName("near_earth_objects")]
    public Dictionary<string, List<NasaNeoApiResponse>> NearEarthObjects { get; set; } = new();
}

public class NasaNeoApiResponse
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("neo_reference_id")]
    public string NeoReferenceId { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("nasa_jpl_url")]
    public string? NasaJplUrl { get; set; }

    [JsonPropertyName("is_potentially_hazardous_asteroid")]
    public bool IsPotentiallyHazardousAsteroid { get; set; }

    [JsonPropertyName("is_sentry_object")]
    public bool IsSentryObject { get; set; }

    [JsonPropertyName("estimated_diameter")]
    public EstimatedDiameter EstimatedDiameter { get; set; } = new();

    [JsonPropertyName("close_approach_data")]
    public List<CloseApproachApiData> CloseApproachData { get; set; } = new();
}

public class EstimatedDiameter
{
    [JsonPropertyName("kilometers")]
    public DiameterRange Kilometers { get; set; } = new();
}

public class DiameterRange
{
    [JsonPropertyName("estimated_diameter_min")]
    public double EstimatedDiameterMin { get; set; }

    [JsonPropertyName("estimated_diameter_max")]
    public double EstimatedDiameterMax { get; set; }
}

public class CloseApproachApiData
{
    [JsonPropertyName("close_approach_date")]
    public string CloseApproachDate { get; set; } = string.Empty;

    [JsonPropertyName("close_approach_date_full")]
    public string? CloseApproachDateFull { get; set; }

    [JsonPropertyName("epoch_date_close_approach")]
    public long EpochDateCloseApproach { get; set; }

    [JsonPropertyName("relative_velocity")]
    public RelativeVelocity RelativeVelocity { get; set; } = new();

    [JsonPropertyName("miss_distance")]
    public MissDistance MissDistance { get; set; } = new();

    [JsonPropertyName("orbiting_body")]
    public string OrbitingBody { get; set; } = "Earth";
}

public class RelativeVelocity
{
    [JsonPropertyName("kilometers_per_second")]
    public string KilometersPerSecond { get; set; } = "0";

    [JsonPropertyName("kilometers_per_hour")]
    public string KilometersPerHour { get; set; } = "0";
}

public class MissDistance
{
    [JsonPropertyName("kilometers")]
    public string Kilometers { get; set; } = "0";

    [JsonPropertyName("lunar")]
    public string Lunar { get; set; } = "0";
}
