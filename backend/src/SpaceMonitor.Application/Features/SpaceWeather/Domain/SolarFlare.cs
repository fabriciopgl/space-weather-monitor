using SpaceMonitor.Core.Abstractions;

namespace SpaceMonitor.Application.Features.SpaceWeather.Domain;

public class SolarFlare : IAuditableEntity
{
    public Guid Id { get; set; }
    public string FlareId { get; set; } = string.Empty;
    public DateTime BeginTime { get; set; }
    public DateTime? PeakTime { get; set; }
    public DateTime? EndTime { get; set; }
    public string ClassType { get; set; } = string.Empty;
    public string? SourceLocation { get; set; }
    public int? ActiveRegionNum { get; set; }
    public string? Note { get; set; }
    public string? Link { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}