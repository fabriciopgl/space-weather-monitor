using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Serilog;
using SpaceMonitor.Application.Features.IssTracker.Dtos;
using SpaceMonitor.Application.Features.IssTracker.Services;
using SpaceMonitor.Application.Integrations.OpenNotify;

namespace SpaceMonitor.Infrastructure.BackgroundJobs;

public class IssTrackingBackgroundService(
    IOpenNotifyClient openNotifyClient,
    IIssPositionBroadcaster broadcaster,
    IMemoryCache memoryCache,
    IOptions<BackgroundJobSettings> settings,
    ILogger logger) : BackgroundService
{
    private readonly BackgroundJobSettings _settings = settings.Value;
    private readonly ILogger _logger = logger.ForContext<IssTrackingBackgroundService>();

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.Information("ISS Tracking Background Service started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await TrackIssPositionAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error tracking ISS position");
            }

            await Task.Delay(TimeSpan.FromSeconds(_settings.IssTrackingIntervalSeconds), stoppingToken);
        }

        _logger.Information("ISS Tracking Background Service stopped");
    }

    private async Task TrackIssPositionAsync(CancellationToken cancellationToken)
    {
        var result = await openNotifyClient.GetCurrentPositionAsync(cancellationToken);

        if (result.IsFailure)
        {
            _logger.Warning("Failed to get ISS position: {Error}", result.Error.Message);
            return;
        }

        var position = new IssPositionResponse(
            result.Value.Latitude,
            result.Value.Longitude,
            result.Value.Timestamp
        );

        memoryCache.Set("iss:current-position", position, TimeSpan.FromSeconds(10));

        await broadcaster.BroadcastPositionAsync(position, cancellationToken);

        _logger.Debug("ISS Position updated: Lat={Latitude}, Lon={Longitude}", position.Latitude, position.Longitude);
    }
}

public class BackgroundJobSettings
{
    public const string SectionName = "BackgroundJobs";

    public string ApodSyncCron { get; set; } = "0 30 0 * * *";
    public int AsteroidSyncIntervalHours { get; set; } = 6;
    public int SolarEventSyncIntervalHours { get; set; } = 1;
    public int IssTrackingIntervalSeconds { get; set; } = 5;
}
