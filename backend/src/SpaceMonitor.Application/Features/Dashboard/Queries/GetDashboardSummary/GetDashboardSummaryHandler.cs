using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using SpaceMonitor.Application.Common.Interfaces;
using SpaceMonitor.Application.Features.AstronomyGallery.Dtos;
using SpaceMonitor.Application.Features.AsteroidWatch.Dtos;
using SpaceMonitor.Application.Features.Dashboard.Dtos;
using SpaceMonitor.Application.Features.IssTracker.Dtos;
using SpaceMonitor.Application.Features.SpaceWeather.Dtos;
using SpaceMonitor.Application.Integrations.OpenNotify;
using SpaceMonitor.Core.Primitives;
using SpaceMonitor.Core.Results;

namespace SpaceMonitor.Application.Features.Dashboard.Queries.GetDashboardSummary;

public class GetDashboardSummaryHandler(IApplicationDbContext context, IDateTimeProvider dateTimeProvider, IMemoryCache memoryCache, IOpenNotifyClient openNotifyClient) 
    : IRequestHandler<GetDashboardSummaryQuery, Result<DashboardSummaryResponse>>
{
    public async Task<Result<DashboardSummaryResponse>> Handle(GetDashboardSummaryQuery request, CancellationToken cancellationToken)
    {
        var today = dateTimeProvider.TodayIn(ApodTimeZone.GetApodTimeZone());
        var now = dateTimeProvider.UtcNow;
        var sevenDaysFromNow = now.AddDays(7);
        var sevenDaysAgo = now.AddDays(-7);

        // Get today's APOD
        var todaysPicture = await context.AstronomyPictures
            .AsNoTracking()
            .Where(p => p.Date == today)
            .Select(p => new AstronomyPictureResponse(
                p.Id, p.Date, p.Title, p.Explanation,
                p.Url, p.HdUrl, p.MediaType, p.Copyright))
            .FirstOrDefaultAsync(cancellationToken);

        // Get asteroid counts
        var upcomingAsteroids = await context.Asteroids
            .AsNoTracking()
            .Include(a => a.CloseApproaches)
            .Where(a => a.CloseApproaches.Any(ca =>
                ca.CloseApproachDate >= now && ca.CloseApproachDate <= sevenDaysFromNow))
            .ToListAsync(cancellationToken);

        var upcomingCount = upcomingAsteroids.Count;
        var hazardousCount = upcomingAsteroids.Count(a => a.IsPotentiallyHazardous);

        // Get nearest asteroid
        AsteroidSummaryResponse? nearestAsteroid = null;
        var nearest = upcomingAsteroids
            .Select(a => new
            {
                Asteroid = a,
                NextApproach = a.CloseApproaches
                    .Where(ca => ca.CloseApproachDate >= now)
                    .OrderBy(ca => ca.MissDistanceKm)
                    .FirstOrDefault()
            })
            .Where(x => x.NextApproach != null)
            .OrderBy(x => x.NextApproach!.MissDistanceKm)
            .FirstOrDefault();

        if (nearest?.NextApproach != null)
        {
            nearestAsteroid = new AsteroidSummaryResponse(
                nearest.Asteroid.Id,
                nearest.Asteroid.NeoReferenceId,
                nearest.Asteroid.Name,
                nearest.Asteroid.EstimatedDiameterMinKm,
                nearest.Asteroid.EstimatedDiameterMaxKm,
                nearest.Asteroid.IsPotentiallyHazardous,
                nearest.NextApproach.CloseApproachDate,
                nearest.NextApproach.MissDistanceKm
            );
        }

        // Get ISS position
        IssPositionResponse? issPosition = null;
        if (memoryCache.TryGetValue<IssPositionResponse>("iss:current-position", out var cachedPosition))
        {
            issPosition = cachedPosition;
        }
        else
        {
            var issResult = await openNotifyClient.GetCurrentPositionAsync(cancellationToken);
            if (issResult.IsSuccess)
            {
                issPosition = new IssPositionResponse(
                    issResult.Value.Latitude,
                    issResult.Value.Longitude,
                    issResult.Value.Timestamp
                );
            }
        }

        // Get space weather summary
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

        var spaceWeather = new SpaceWeatherSummaryResponse(
            flaresCount,
            cmesCount,
            mostRecentFlare?.ClassType,
            mostRecentFlare?.BeginTime,
            mostRecentCme?.StartTime
        );

        return Result.Success(new DashboardSummaryResponse(
            todaysPicture,
            upcomingCount,
            hazardousCount,
            nearestAsteroid,
            issPosition,
            spaceWeather
        ));
    }
}
