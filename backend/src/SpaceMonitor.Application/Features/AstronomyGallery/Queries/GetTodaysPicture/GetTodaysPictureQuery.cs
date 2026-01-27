using MediatR;
using SpaceMonitor.Application.Common.Behaviors;
using SpaceMonitor.Application.Features.AstronomyGallery.Dtos;
using SpaceMonitor.Core.Results;

namespace SpaceMonitor.Application.Features.AstronomyGallery.Queries.GetTodaysPicture;

public record GetTodaysPictureQuery : IRequest<Result<AstronomyPictureResponse>>, ICacheable
{
    public string CacheKey => "apod:today";
    public TimeSpan? CacheDuration => TimeSpan.FromHours(1);
}