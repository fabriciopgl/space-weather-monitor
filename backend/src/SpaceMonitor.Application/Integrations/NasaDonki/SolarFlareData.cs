namespace SpaceMonitor.Application.Integrations.NasaDonki;

public record SolarFlareData(
    string FlareId,
    DateTime BeginTime,
    DateTime? PeakTime,
    DateTime? EndTime,
    string ClassType,
    string? SourceLocation,
    int? ActiveRegionNum,
    string? Note,
    string? Link
);