namespace SpaceMonitor.Application.BackgroundJobs;

public interface ISolarEventSyncJob
{
    Task SyncSolarEventsAsync(int days = 7, CancellationToken cancellationToken = default);
}