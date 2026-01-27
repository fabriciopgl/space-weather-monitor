using Microsoft.AspNetCore.SignalR;
using SpaceMonitor.Application.Features.IssTracker.Dtos;
using ILogger = Serilog.ILogger;

namespace SpaceMonitor.WebApi.Hubs;

public interface IIssPositionHubClient
{
    Task ReceiveIssPosition(IssPositionResponse position);
}

public class IssPositionHub(ILogger logger) : Hub<IIssPositionHubClient>
{
    public override async Task OnConnectedAsync()
    {
        logger.Information("Client connected: {ConnectionId}", Context.ConnectionId);
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        logger.Information("Client disconnected: {ConnectionId}", Context.ConnectionId);
        await base.OnDisconnectedAsync(exception);
    }
}
