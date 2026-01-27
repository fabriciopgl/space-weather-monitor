using SpaceMonitor.Core.Abstractions;

namespace SpaceMonitor.Application.Features.AsteroidWatch.Domain;

public class CloseApproach : IEntity
{
    public Guid Id { get; set; }
    public Guid AsteroidId { get; set; }
    public DateTime CloseApproachDate { get; set; }
    public double RelativeVelocityKmPerSecond { get; set; }
    public double RelativeVelocityKmPerHour { get; set; }
    public double MissDistanceKm { get; set; }
    public double MissDistanceLunar { get; set; }
    public string OrbitingBody { get; set; } = "Earth";

    public Asteroid Asteroid { get; set; } = null!;
}
