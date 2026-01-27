using Microsoft.EntityFrameworkCore;
using Npgsql;
using Serilog;
using SpaceMonitor.Application.BackgroundJobs;
using SpaceMonitor.Application.Common.Interfaces;
using SpaceMonitor.Application.Features.AstronomyGallery.Domain;
using SpaceMonitor.Application.Integrations.NasaApod;
using SpaceMonitor.Core.Primitives;

namespace SpaceMonitor.Infrastructure.BackgroundJobs;

public class ApodSyncJob(IApplicationDbContext context, INasaApodClient apodClient, IDateTimeProvider dateTimeProvider, ILogger logger) : IApodSyncJob
{
    private readonly ILogger _logger = logger.ForContext<ApodSyncJob>();

    public async Task SyncTodaysApodAsync(CancellationToken cancellationToken = default)
    {
        var apodTimeZone = ApodTimeZone.GetApodTimeZone();
        var today = dateTimeProvider.TodayIn(apodTimeZone);

        _logger.Information("Starting APOD sync for {Date}", today);

        var exists = await context.AstronomyPictures
            .AnyAsync(p => p.Date == today, cancellationToken);

        if (exists)
        {
            _logger.Information("APOD for {Date} already exists, skipping", today);
            return;
        }

        var result = await apodClient.GetApodByDateAsync(today, cancellationToken);
        if (result.IsFailure)
        {
            _logger.Error("Failed to fetch APOD: {Error}", result.Error.Message);
            return;
        }

        var apod = result.Value;

        var picture = new AstronomyPicture
        {
            Id = Guid.NewGuid(),
            Date = apod.Date,
            Title = apod.Title,
            Explanation = apod.Explanation,
            Url = apod.Url,
            HdUrl = apod.HdUrl ?? string.Empty,
            MediaType = apod.MediaType,
            Copyright = apod.Copyright,
            CreatedAt = dateTimeProvider.UtcNow
        };

        context.AstronomyPictures.Add(picture);

        try
        {
            await context.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            _logger.Information("APOD for {Date} already exists, skipping", today);
            return;
        }

        _logger.Information("Successfully synced APOD for {Date}: {Title}", today, apod.Title);
    }

    private static bool IsUniqueViolation(DbUpdateException ex)
    {
        return ex.InnerException is PostgresException { SqlState: PostgresErrorCodes.UniqueViolation };
    }
}
