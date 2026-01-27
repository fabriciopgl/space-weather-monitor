using SpaceMonitor.Application.Features.IssTracker.Dtos;

namespace SpaceMonitor.Application.Features.IssTracker.Services;

public interface IIssPositionBroadcaster
{
    Task BroadcastPositionAsync(IssPositionResponse position, CancellationToken cancellationToken = default);
}