using MediatR;
using Microsoft.EntityFrameworkCore;
using SpaceMonitor.Application.Common.Interfaces;
using SpaceMonitor.Application.Features.SpaceWeather.Dtos;
using SpaceMonitor.Core.Primitives;
using SpaceMonitor.Core.Results;

namespace SpaceMonitor.Application.Features.SpaceWeather.Queries.GetRecentSolarFlares;

public class GetRecentSolarFlaresHandler(IApplicationDbContext context, IDateTimeProvider dateTimeProvider) 
    : IRequestHandler<GetRecentSolarFlaresQuery, Result<PaginatedSolarFlareResponse>>
{
    public async Task<Result<PaginatedSolarFlareResponse>> Handle(GetRecentSolarFlaresQuery request, CancellationToken cancellationToken)
    {
        var startDate = dateTimeProvider.UtcNow.AddDays(-request.Days);

        var query = context.SolarFlares
            .AsNoTracking()
            .Where(f => f.BeginTime >= startDate);

        var totalCount = await query.CountAsync(cancellationToken);

        var flares = await query
            .OrderByDescending(f => f.BeginTime)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(f => new SolarFlareResponse(
                f.Id,
                f.FlareId,
                f.BeginTime,
                f.PeakTime,
                f.EndTime,
                f.ClassType,
                f.SourceLocation,
                f.Note
            ))
            .ToListAsync(cancellationToken);

        var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

        return Result.Success(new PaginatedSolarFlareResponse(
            flares,
            totalCount,
            request.Page,
            request.PageSize,
            totalPages
        ));
    }
}
