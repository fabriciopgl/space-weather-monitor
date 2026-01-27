namespace SpaceMonitor.Application.Features.AsteroidWatch.Dtos;

public record AsteroidDetailResponse(
    Guid Id,
    string NeoReferenceId,
    string Name,
    double EstimatedDiameterMinKm,
    double EstimatedDiameterMaxKm,
    bool IsPotentiallyHazardous,
    bool IsSentryObject,
    string? NasaJplUrl,
    IReadOnlyList<CloseApproachResponse> CloseApproaches
);

public record CloseApproachResponse(
    DateTime CloseApproachDate,
    double RelativeVelocityKmPerHour,
    double MissDistanceKm,
    double MissDistanceLunar,
    string OrbitingBody
);
