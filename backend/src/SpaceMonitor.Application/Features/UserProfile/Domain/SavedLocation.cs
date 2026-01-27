using SpaceMonitor.Core.Abstractions;

namespace SpaceMonitor.Application.Features.UserProfile.Domain;

public class SavedLocation : IEntity
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Name { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public double? Altitude { get; set; }

    public User User { get; set; } = null!;
}