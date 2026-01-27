namespace SpaceMonitor.Application.Integrations.NasaNeo;

public record CloseApproachData(
    DateTime CloseApproachDate,
    double RelativeVelocityKmPerSecond,
    double RelativeVelocityKmPerHour,
    double MissDistanceKm,
    double MissDistanceLunar,
    string OrbitingBody
);