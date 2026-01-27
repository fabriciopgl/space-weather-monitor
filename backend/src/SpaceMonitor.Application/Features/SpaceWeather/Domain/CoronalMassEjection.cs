using SpaceMonitor.Core.Abstractions;

namespace SpaceMonitor.Application.Features.SpaceWeather.Domain;

public class CoronalMassEjection : IAuditableEntity
{
    public Guid Id { get; set; }
    public string ActivityId { get; set; } = string.Empty;
    public DateTime StartTime { get; set; }
    public string? SourceLocation { get; set; }
    public int? ActiveRegionNum { get; set; }
    public string? Note { get; set; }
    public string? Link { get; set; }
    public double? Speed { get; set; }
    public double? HalfAngle { get; set; }
    public double? Latitude { get; set; }
    public double? Longitude { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}