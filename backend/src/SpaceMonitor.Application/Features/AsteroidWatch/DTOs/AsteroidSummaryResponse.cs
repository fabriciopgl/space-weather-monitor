namespace SpaceMonitor.Application.Features.AsteroidWatch.Dtos;

public record AsteroidSummaryResponse(
    Guid Id,
    string NeoReferenceId,
    string Name,
    double EstimatedDiameterMinKm,
    double EstimatedDiameterMaxKm,
    bool IsPotentiallyHazardous,
    DateTime NextCloseApproachDate,
    double NextCloseApproachDistanceKm
);

public record PaginatedAsteroidResponse(
    IReadOnlyList<AsteroidSummaryResponse> Items,
    int TotalCount,
    int Page,
    int PageSize,
    int TotalPages
);
