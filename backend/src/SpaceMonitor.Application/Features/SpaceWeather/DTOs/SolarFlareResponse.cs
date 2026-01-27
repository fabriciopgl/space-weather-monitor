namespace SpaceMonitor.Application.Features.SpaceWeather.Dtos;

public record SolarFlareResponse(
    Guid Id,
    string FlareId,
    DateTime BeginTime,
    DateTime? PeakTime,
    DateTime? EndTime,
    string ClassType,
    string? SourceLocation,
    string? Note
);

public record PaginatedSolarFlareResponse(
    IReadOnlyList<SolarFlareResponse> Items,
    int TotalCount,
    int Page,
    int PageSize,
    int TotalPages
);