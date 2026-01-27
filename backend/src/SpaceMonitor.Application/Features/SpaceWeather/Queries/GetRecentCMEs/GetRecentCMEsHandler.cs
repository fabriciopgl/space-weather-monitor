using MediatR;
using Microsoft.EntityFrameworkCore;
using SpaceMonitor.Application.Common.Interfaces;
using SpaceMonitor.Application.Features.SpaceWeather.Dtos;
using SpaceMonitor.Core.Primitives;
using SpaceMonitor.Core.Results;

namespace SpaceMonitor.Application.Features.SpaceWeather.Queries.GetRecentCMEs;

public class GetRecentCMEsHandler(IApplicationDbContext context, IDateTimeProvider dateTimeProvider) : IRequestHandler<GetRecentCMEsQuery, Result<PaginatedCMEResponse>>
{
    public async Task<Result<PaginatedCMEResponse>> Handle(GetRecentCMEsQuery request, CancellationToken cancellationToken)
    {
        var startDate = dateTimeProvider.UtcNow.AddDays(-request.Days);

        var query = context.CoronalMassEjections
            .AsNoTracking()
            .Where(c => c.StartTime >= startDate);

        var totalCount = await query.CountAsync(cancellationToken);

        var cmes = await query
            .OrderByDescending(c => c.StartTime)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(c => new CMEResponse(
                c.Id,
                c.ActivityId,
                c.StartTime,
                c.SourceLocation,
                c.Speed,
                c.Note
            ))
            .ToListAsync(cancellationToken);

        var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

        return Result.Success(new PaginatedCMEResponse(
            cmes,
            totalCount,
            request.Page,
            request.PageSize,
            totalPages
        ));
    }
}
