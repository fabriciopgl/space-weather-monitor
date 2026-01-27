using MediatR;
using SpaceMonitor.Application.Features.AstronomyGallery.Dtos;
using SpaceMonitor.Core.Results;

namespace SpaceMonitor.Application.Features.AstronomyGallery.Queries.GetPictureHistory;

public record GetPictureHistoryQuery(
    int Page = 1,
    int PageSize = 10,
    DateOnly? StartDate = null,
    DateOnly? EndDate = null
) : IRequest<Result<PaginatedAstronomyPictureResponse>>;
