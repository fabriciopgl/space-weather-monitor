namespace SpaceMonitor.Application.Features.AstronomyGallery.Dtos;

public record AstronomyPictureResponse(
    Guid Id,
    DateOnly Date,
    string Title,
    string Explanation,
    string Url,
    string HdUrl,
    string MediaType,
    string? Copyright
);

public record PaginatedAstronomyPictureResponse(
    IReadOnlyList<AstronomyPictureResponse> Items,
    int TotalCount,
    int Page,
    int PageSize,
    int TotalPages
);
