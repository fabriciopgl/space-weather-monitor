using SpaceMonitor.Core.Abstractions;

namespace SpaceMonitor.Application.Features.AsteroidWatch.Domain;

public class Asteroid : IAuditableEntity
{
    public Guid Id { get; set; }
    public string NeoReferenceId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public double EstimatedDiameterMinKm { get; set; }
    public double EstimatedDiameterMaxKm { get; set; }
    public bool IsPotentiallyHazardous { get; set; }
    public bool IsSentryObject { get; set; }
    public string? NasaJplUrl { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public ICollection<CloseApproach> CloseApproaches { get; set; } = [];
}
