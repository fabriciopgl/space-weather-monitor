using SpaceMonitor.Core.Results;

namespace SpaceMonitor.Application.Integrations.NasaNeo;

public interface INasaNeoClient
{
    Task<Result<IReadOnlyList<AsteroidData>>> GetAsteroidsFeedAsync(DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken = default);
    Task<Result<AsteroidData>> GetAsteroidByIdAsync(string neoReferenceId, CancellationToken cancellationToken = default);
}