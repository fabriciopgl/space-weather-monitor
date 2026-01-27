using Microsoft.AspNetCore.SignalR;
using SpaceMonitor.Application.Features.IssTracker.Dtos;
using SpaceMonitor.Application.Features.IssTracker.Services;

namespace SpaceMonitor.Infrastructure.SignalR;

public interface IIssPositionHub
{
    Task ReceiveIssPosition(IssPositionResponse position);
}

public class IssPositionBroadcaster(IHubContext<IssPositionHub, IIssPositionHub> hubContext) : IIssPositionBroadcaster
{
    public async Task BroadcastPositionAsync(IssPositionResponse position, CancellationToken cancellationToken = default)
        => await hubContext.Clients.All.ReceiveIssPosition(position);
}

public class IssPositionHub : Hub<IIssPositionHub>
{
    public override async Task OnConnectedAsync()
        => await base.OnConnectedAsync();

    public override async Task OnDisconnectedAsync(Exception? exception)
        => await base.OnDisconnectedAsync(exception);
}