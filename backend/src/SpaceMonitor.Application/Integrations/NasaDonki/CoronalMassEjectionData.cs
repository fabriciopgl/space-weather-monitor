namespace SpaceMonitor.Application.Integrations.NasaDonki;

public record CoronalMassEjectionData(
    string ActivityId,
    DateTime StartTime,
    string? SourceLocation,
    int? ActiveRegionNum,
    string? Note,
    string? Link,
    double? Speed,
    double? HalfAngle,
    double? Latitude,
    double? Longitude
);