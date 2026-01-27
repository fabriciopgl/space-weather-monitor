using SpaceMonitor.Core.Abstractions;

namespace SpaceMonitor.Application.Features.AstronomyGallery.Domain;

public class AstronomyPicture : IAuditableEntity
{
    public Guid Id { get; set; }
    public DateOnly Date { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Explanation { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
    public string HdUrl { get; set; } = string.Empty;
    public string MediaType { get; set; } = string.Empty;
    public string? Copyright { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}