using SpaceMonitor.Core.Results;

namespace SpaceMonitor.Application.Integrations.NasaDonki;

public interface INasaDonkiClient
{
    Task<Result<IReadOnlyList<SolarFlareData>>> GetSolarFlaresAsync(DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken = default);
    Task<Result<IReadOnlyList<CoronalMassEjectionData>>> GetCMEsAsync(DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken = default);
}