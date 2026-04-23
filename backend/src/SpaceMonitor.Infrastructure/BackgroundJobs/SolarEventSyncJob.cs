using Microsoft.EntityFrameworkCore;
using Npgsql;
using Serilog;
using SpaceMonitor.Application.BackgroundJobs;
using SpaceMonitor.Application.Common.Interfaces;
using SpaceMonitor.Application.Features.SpaceWeather.Domain;
using SpaceMonitor.Application.Integrations.NasaDonki;
using SpaceMonitor.Core.Primitives;

namespace SpaceMonitor.Infrastructure.BackgroundJobs;

public class SolarEventSyncJob(IApplicationDbContext context, INasaDonkiClient donkiClient, IDateTimeProvider dateTimeProvider, ILogger logger) : ISolarEventSyncJob
{
    private readonly ILogger _logger = logger.ForContext<SolarEventSyncJob>();

    public async Task SyncSolarEventsAsync(int days = 7, CancellationToken cancellationToken = default)
    {
        var endDate = dateTimeProvider.TodayIn(TimeZoneInfo.Utc);
        var startDate = endDate.AddDays(-days);

        _logger.Information("Starting solar event sync from {StartDate} to {EndDate}", startDate, endDate);

        await SyncSolarFlaresAsync(startDate, endDate, cancellationToken);
        await SyncCMEsAsync(startDate, endDate, cancellationToken);
    }

    private async Task SyncSolarFlaresAsync(DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken)
    {
        var result = await donkiClient.GetSolarFlaresAsync(startDate, endDate, cancellationToken);

        if (result.IsFailure)
        {
            _logger.Error("Failed to fetch solar flares: {Error}", result.Error.Message);
            return;
        }

        var now = dateTimeProvider.UtcNow;
        var newCount = 0;

        foreach (var flareData in result.Value)
        {
            var exists = await context.SolarFlares
                .AnyAsync(f => f.FlareId == flareData.FlareId, cancellationToken);

            if (exists)
            {
                continue;
            }

            var flare = new SolarFlare
            {
                Id = Guid.NewGuid(),
                FlareId = flareData.FlareId,
                BeginTime = flareData.BeginTime,
                PeakTime = flareData.PeakTime,
                EndTime = flareData.EndTime,
                ClassType = flareData.ClassType,
                SourceLocation = flareData.SourceLocation,
                ActiveRegionNum = flareData.ActiveRegionNum,
                Note = flareData.Note,
                Link = flareData.Link,
                CreatedAt = now
            };

            context.SolarFlares.Add(flare);
            newCount++;
        }

        try
        {
            await context.SaveChangesAsync(cancellationToken);
            _logger.Information("Solar flare sync completed. New: {NewCount}", newCount);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            _logger.Warning(ex, "Concurrency conflict while saving solar flares. This is expected when multiple instances are running. New: {NewCount}", newCount);
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            _logger.Warning(ex, "Unique constraint violation while saving solar flares. Data may have been inserted by another instance. New: {NewCount}", newCount);
        }
    }

    private async Task SyncCMEsAsync(DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken)
    {
        var result = await donkiClient.GetCMEsAsync(startDate, endDate, cancellationToken);

        if (result.IsFailure)
        {
            _logger.Error("Failed to fetch CMEs: {Error}", result.Error.Message);
            return;
        }

        var now = dateTimeProvider.UtcNow;
        var newCount = 0;

        foreach (var cmeData in result.Value)
        {
            var exists = await context.CoronalMassEjections
                .AnyAsync(c => c.ActivityId == cmeData.ActivityId, cancellationToken);

            if (exists)
                continue;

            var cme = new CoronalMassEjection
            {
                Id = Guid.NewGuid(),
                ActivityId = cmeData.ActivityId,
                StartTime = cmeData.StartTime,
                SourceLocation = cmeData.SourceLocation,
                ActiveRegionNum = cmeData.ActiveRegionNum,
                Note = cmeData.Note,
                Link = cmeData.Link,
                Speed = cmeData.Speed,
                HalfAngle = cmeData.HalfAngle,
                Latitude = cmeData.Latitude,
                Longitude = cmeData.Longitude,
                CreatedAt = now
            };

            context.CoronalMassEjections.Add(cme);
            newCount++;
        }

        try
        {
            await context.SaveChangesAsync(cancellationToken);
            _logger.Information("CME sync completed. New: {NewCount}", newCount);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            _logger.Warning(ex, "Concurrency conflict while saving CMEs. This is expected when multiple instances are running. New: {NewCount}", newCount);
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            _logger.Warning(ex, "Unique constraint violation while saving CMEs. Data may have been inserted by another instance. New: {NewCount}", newCount);
        }
    }

    private static bool IsUniqueViolation(DbUpdateException ex)
    {
        return ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation };
    }
}
