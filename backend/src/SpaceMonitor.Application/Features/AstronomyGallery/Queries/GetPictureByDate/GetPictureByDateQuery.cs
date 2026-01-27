using MediatR;
using SpaceMonitor.Application.Common.Behaviors;
using SpaceMonitor.Application.Features.AstronomyGallery.Dtos;
using SpaceMonitor.Core.Results;

namespace SpaceMonitor.Application.Features.AstronomyGallery.Queries.GetPictureByDate;

public record GetPictureByDateQuery(DateOnly Date) : IRequest<Result<AstronomyPictureResponse>>, ICacheable
{
    public string CacheKey => $"apod:{Date:yyyy-MM-dd}";
    public TimeSpan? CacheDuration => TimeSpan.FromHours(24);
}