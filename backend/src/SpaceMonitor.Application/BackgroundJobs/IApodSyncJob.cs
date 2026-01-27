namespace SpaceMonitor.Application.BackgroundJobs;

public interface IApodSyncJob
{
    Task SyncTodaysApodAsync(CancellationToken cancellationToken = default);
}