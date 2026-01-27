using SpaceMonitor.Core.Results;

namespace SpaceMonitor.Application.Integrations.NasaApod;

public interface INasaApodClient
{
    Task<Result<ApodData>> GetTodaysApodAsync(CancellationToken cancellationToken = default);
    Task<Result<ApodData>> GetApodByDateAsync(DateOnly date, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<ApodData>>> GetApodRangeAsync(DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken = default);
}