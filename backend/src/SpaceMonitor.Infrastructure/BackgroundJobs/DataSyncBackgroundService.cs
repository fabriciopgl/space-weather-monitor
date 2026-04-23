using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Serilog;
using SpaceMonitor.Application.BackgroundJobs;

namespace SpaceMonitor.Infrastructure.BackgroundJobs;

public class DataSyncBackgroundService(IServiceScopeFactory scopeFactory, IOptions<BackgroundJobSettings> settings, ILogger logger) : BackgroundService
{
    private readonly BackgroundJobSettings _settings = settings.Value;
    private readonly ILogger _logger = logger.ForContext<DataSyncBackgroundService>();

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.Information("Data Sync Background Service started");

        // Initial sync on startup
        await RunAllSyncsAsync(stoppingToken);

        // Schedule periodic syncs
        var apodTimer = new PeriodicTimer(TimeSpan.FromHours(24));
        var asteroidTimer = new PeriodicTimer(TimeSpan.FromHours(_settings.AsteroidSyncIntervalHours));
        var solarEventTimer = new PeriodicTimer(TimeSpan.FromHours(_settings.SolarEventSyncIntervalHours));

        var apodTask = RunPeriodicAsync(apodTimer, SyncApodAsync, stoppingToken);
        var asteroidTask = RunPeriodicAsync(asteroidTimer, SyncAsteroidsAsync, stoppingToken);
        var solarEventTask = RunPeriodicAsync(solarEventTimer, SyncSolarEventsAsync, stoppingToken);

        await Task.WhenAll(apodTask, asteroidTask, solarEventTask);

        _logger.Information("Data Sync Background Service stopped");
    }

    private async Task RunPeriodicAsync(PeriodicTimer timer, Func<CancellationToken, Task> action, CancellationToken stoppingToken)
    {
        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                await action(stoppingToken);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error in periodic sync");
            }
        }
    }

    private async Task RunAllSyncsAsync(CancellationToken cancellationToken)
    {
        try
        {
            await SyncApodAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error syncing APOD on startup");
        }

        try
        {
            await SyncAsteroidsAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error syncing asteroids on startup");
        }

        try
        {
            await SyncSolarEventsAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.Error(ex, "Error syncing solar events on startup");
        }
    }

    private async Task SyncApodAsync(CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateScope();
        var job = scope.ServiceProvider.GetRequiredService<IApodSyncJob>();
        await job.SyncTodaysApodAsync(cancellationToken);
    }

    private async Task SyncAsteroidsAsync(CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateScope();
        var job = scope.ServiceProvider.GetRequiredService<IAsteroidSyncJob>();
        await job.SyncAsteroidsAsync(7, cancellationToken);
    }

    private async Task SyncSolarEventsAsync(CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateScope();
        var job = scope.ServiceProvider.GetRequiredService<ISolarEventSyncJob>();
        await job.SyncSolarEventsAsync(7, cancellationToken);
    }
}
