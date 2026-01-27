namespace SpaceMonitor.Application.Integrations.NasaNeo;

public record AsteroidData(
    string NeoReferenceId,
    string Name,
    double EstimatedDiameterMinKm,
    double EstimatedDiameterMaxKm,
    bool IsPotentiallyHazardous,
    bool IsSentryObject,
    string? NasaJplUrl,
    IReadOnlyList<CloseApproachData> CloseApproaches
);