using MediatR;
using SpaceMonitor.Application.Common.Behaviors;
using SpaceMonitor.Application.Features.AsteroidWatch.Dtos;
using SpaceMonitor.Core.Results;

namespace SpaceMonitor.Application.Features.AsteroidWatch.Queries.GetUpcomingAsteroids;

public record GetUpcomingAsteroidsQuery(int Days = 7, int Page = 1, int PageSize = 20) : IRequest<Result<PaginatedAsteroidResponse>>, ICacheable
{
    public string CacheKey => $"asteroids:upcoming:{Days}:{Page}:{PageSize}";
    public TimeSpan? CacheDuration => TimeSpan.FromMinutes(30);
}
