using SpaceMonitor.Core.Results;

namespace SpaceMonitor.Application.Integrations.OpenNotify;

public interface IOpenNotifyClient
{
    Task<Result<IssPositionData>> GetCurrentPositionAsync(CancellationToken cancellationToken = default);
}