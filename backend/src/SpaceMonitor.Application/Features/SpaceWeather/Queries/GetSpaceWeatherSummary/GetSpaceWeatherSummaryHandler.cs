using MediatR;
using Microsoft.EntityFrameworkCore;
using SpaceMonitor.Application.Common.Interfaces;
using SpaceMonitor.Application.Features.SpaceWeather.Dtos;
using SpaceMonitor.Core.Primitives;
using SpaceMonitor.Core.Results;

namespace SpaceMonitor.Application.Features.SpaceWeather.Queries.GetSpaceWeatherSummary;

public class GetSpaceWeatherSummaryHandler(IApplicationDbContext context, IDateTimeProvider dateTimeProvider) 
    : IRequestHandler<GetSpaceWeatherSummaryQuery, Result<SpaceWeatherSummaryResponse>>
{
    public async Task<Result<SpaceWeatherSummaryResponse>> Handle(GetSpaceWeatherSummaryQuery request, CancellationToken cancellationToken)
    {
        var sevenDaysAgo = dateTimeProvider.UtcNow.AddDays(-7);

        var flaresCount = await context.SolarFlares
            .AsNoTracking()
            .CountAsync(f => f.BeginTime >= sevenDaysAgo, cancellationToken);

        var cmesCount = await context.CoronalMassEjections
            .AsNoTracking()
            .CountAsync(c => c.StartTime >= sevenDaysAgo, cancellationToken);

        var mostRecentFlare = await context.SolarFlares
            .AsNoTracking()
            .OrderByDescending(f => f.BeginTime)
            .FirstOrDefaultAsync(cancellationToken);

        var mostRecentCme = await context.CoronalMassEjections
            .AsNoTracking()
            .OrderByDescending(c => c.StartTime)
            .FirstOrDefaultAsync(cancellationToken);

        return Result.Success(new SpaceWeatherSummaryResponse(
            flaresCount,
            cmesCount,
            mostRecentFlare?.ClassType,
            mostRecentFlare?.BeginTime,
            mostRecentCme?.StartTime
        ));
    }
}
