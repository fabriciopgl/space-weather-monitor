namespace SpaceMonitor.Application.Features.SpaceWeather.Dtos;

public record CMEResponse(
    Guid Id,
    string ActivityId,
    DateTime StartTime,
    string? SourceLocation,
    double? Speed,
    string? Note
);

public record PaginatedCMEResponse(
    IReadOnlyList<CMEResponse> Items,
    int TotalCount,
    int Page,
    int PageSize,
    int TotalPages
);