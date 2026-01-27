namespace SpaceMonitor.Application.Integrations.OpenNotify;

public record IssPositionData(
    double Latitude,
    double Longitude,
    DateTime Timestamp
);