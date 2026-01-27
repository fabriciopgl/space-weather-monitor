namespace SpaceMonitor.Application.Features.IssTracker.Dtos;

public record IssPositionResponse(
    double Latitude,
    double Longitude,
    DateTime Timestamp
);