namespace SpaceMonitor.Application.BackgroundJobs;

public interface IAsteroidSyncJob
{
    Task SyncAsteroidsAsync(int days = 7, CancellationToken cancellationToken = default);
}