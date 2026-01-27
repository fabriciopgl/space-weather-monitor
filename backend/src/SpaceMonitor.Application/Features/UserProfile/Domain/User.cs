using SpaceMonitor.Core.Abstractions;

namespace SpaceMonitor.Application.Features.UserProfile.Domain;

public class User : IAuditableEntity
{
    public Guid Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? DisplayName { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public ICollection<SavedLocation> SavedLocations { get; set; } = [];
}