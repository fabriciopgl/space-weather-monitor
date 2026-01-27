namespace SpaceMonitor.Application.Features.UserProfile.Dtos;

public record SavedLocationResponse(
    Guid Id,
    string Name,
    double Latitude,
    double Longitude,
    double? Altitude
);