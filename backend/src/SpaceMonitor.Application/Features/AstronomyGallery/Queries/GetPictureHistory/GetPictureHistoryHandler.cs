using MediatR;
using Microsoft.EntityFrameworkCore;
using SpaceMonitor.Application.Common.Interfaces;
using SpaceMonitor.Application.Features.AstronomyGallery.Dtos;
using SpaceMonitor.Core.Results;

namespace SpaceMonitor.Application.Features.AstronomyGallery.Queries.GetPictureHistory;

public class GetPictureHistoryHandler(IApplicationDbContext context) : IRequestHandler<GetPictureHistoryQuery, Result<PaginatedAstronomyPictureResponse>>
{
    public async Task<Result<PaginatedAstronomyPictureResponse>> Handle(GetPictureHistoryQuery request, CancellationToken cancellationToken)
    {
        var query = context.AstronomyPictures.AsNoTracking();

        if (request.StartDate.HasValue)
            query = query.Where(p => p.Date >= request.StartDate.Value);

        if (request.EndDate.HasValue)
            query = query.Where(p => p.Date <= request.EndDate.Value);

        var totalCount = await query.CountAsync(cancellationToken);

        var pictures = await query
            .OrderByDescending(p => p.Date)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(p => new AstronomyPictureResponse(
                p.Id,
                p.Date,
                p.Title,
                p.Explanation,
                p.Url,
                p.HdUrl,
                p.MediaType,
                p.Copyright
            ))
            .ToListAsync(cancellationToken);

        var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

        return Result.Success(new PaginatedAstronomyPictureResponse(
            pictures,
            totalCount,
            request.Page,
            request.PageSize,
            totalPages
        ));
    }
}
