namespace SpaceMonitor.Application.Integrations.NasaApod;

public record ApodData(
    DateOnly Date,
    string Title,
    string Explanation,
    string Url,
    string? HdUrl,
    string MediaType,
    string? Copyright
);