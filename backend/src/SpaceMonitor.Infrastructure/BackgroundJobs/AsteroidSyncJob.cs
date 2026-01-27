using Microsoft.EntityFrameworkCore;
using Serilog;
using SpaceMonitor.Application.BackgroundJobs;
using SpaceMonitor.Application.Common.Interfaces;
using SpaceMonitor.Application.Features.AsteroidWatch.Domain;
using SpaceMonitor.Application.Integrations.NasaNeo;
using SpaceMonitor.Core.Primitives;

namespace SpaceMonitor.Infrastructure.BackgroundJobs;

public class AsteroidSyncJob(IApplicationDbContext context, INasaNeoClient neoClient, IDateTimeProvider dateTimeProvider, ILogger logger) : IAsteroidSyncJob
{
    private readonly ILogger _logger = logger.ForContext<AsteroidSyncJob>();

    public async Task SyncAsteroidsAsync(int days = 7, CancellationToken cancellationToken = default)
    {
        var startDate = dateTimeProvider.TodayIn(TimeZoneInfo.Utc);
        var endDate = startDate.AddDays(days);

        _logger.Information("Starting asteroid sync from {StartDate} to {EndDate}", startDate, endDate);

        var result = await neoClient.GetAsteroidsFeedAsync(startDate, endDate, cancellationToken);

        if (result.IsFailure)
        {
            _logger.Error("Failed to fetch asteroids: {Error}", result.Error.Message);
            return;
        }

        var asteroids = result.Value;
        var now = dateTimeProvider.UtcNow;
        var newCount = 0;
        var updatedCount = 0;

        foreach (var asteroidData in asteroids)
        {
            var existing = await context.Asteroids
                .Include(a => a.CloseApproaches)
                .FirstOrDefaultAsync(a => a.NeoReferenceId == asteroidData.NeoReferenceId, cancellationToken);

            if (existing is null)
            {
                var asteroid = new Asteroid
                {
                    Id = Guid.NewGuid(),
                    NeoReferenceId = asteroidData.NeoReferenceId,
                    Name = asteroidData.Name,
                    EstimatedDiameterMinKm = asteroidData.EstimatedDiameterMinKm,
                    EstimatedDiameterMaxKm = asteroidData.EstimatedDiameterMaxKm,
                    IsPotentiallyHazardous = asteroidData.IsPotentiallyHazardous,
                    IsSentryObject = asteroidData.IsSentryObject,
                    NasaJplUrl = asteroidData.NasaJplUrl,
                    CreatedAt = now,
                    CloseApproaches = [.. asteroidData.CloseApproaches.Select(ca => new CloseApproach
                    {
                        Id = Guid.NewGuid(),
                        CloseApproachDate = ca.CloseApproachDate,
                        RelativeVelocityKmPerSecond = ca.RelativeVelocityKmPerSecond,
                        RelativeVelocityKmPerHour = ca.RelativeVelocityKmPerHour,
                        MissDistanceKm = ca.MissDistanceKm,
                        MissDistanceLunar = ca.MissDistanceLunar,
                        OrbitingBody = ca.OrbitingBody
                    })]
                };

                context.Asteroids.Add(asteroid);
                newCount++;
            }
            else
            {
                existing.Name = asteroidData.Name;
                existing.EstimatedDiameterMinKm = asteroidData.EstimatedDiameterMinKm;
                existing.EstimatedDiameterMaxKm = asteroidData.EstimatedDiameterMaxKm;
                existing.IsPotentiallyHazardous = asteroidData.IsPotentiallyHazardous;
                existing.IsSentryObject = asteroidData.IsSentryObject;
                existing.NasaJplUrl = asteroidData.NasaJplUrl;
                existing.UpdatedAt = now;

                // Add new close approaches
                foreach (var caData in asteroidData.CloseApproaches)
                {
                    var existingCa = existing.CloseApproaches
                        .FirstOrDefault(ca => ca.CloseApproachDate == caData.CloseApproachDate);

                    if (existingCa is null)
                    {
                        existing.CloseApproaches.Add(new CloseApproach
                        {
                            Id = Guid.NewGuid(),
                            AsteroidId = existing.Id,
                            CloseApproachDate = caData.CloseApproachDate,
                            RelativeVelocityKmPerSecond = caData.RelativeVelocityKmPerSecond,
                            RelativeVelocityKmPerHour = caData.RelativeVelocityKmPerHour,
                            MissDistanceKm = caData.MissDistanceKm,
                            MissDistanceLunar = caData.MissDistanceLunar,
                            OrbitingBody = caData.OrbitingBody
                        });
                    }
                }

                updatedCount++;
            }
        }

        await context.SaveChangesAsync(cancellationToken);

        _logger.Information("Asteroid sync completed. New: {NewCount}, Updated: {UpdatedCount}", newCount, updatedCount);
    }
}
