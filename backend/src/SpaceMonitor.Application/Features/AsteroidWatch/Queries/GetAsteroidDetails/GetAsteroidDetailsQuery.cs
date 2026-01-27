using MediatR;
using SpaceMonitor.Application.Common.Behaviors;
using SpaceMonitor.Application.Features.AsteroidWatch.Dtos;
using SpaceMonitor.Core.Results;

namespace SpaceMonitor.Application.Features.AsteroidWatch.Queries.GetAsteroidDetails;

public record GetAsteroidDetailsQuery(string Id) : IRequest<Result<AsteroidDetailResponse>>, ICacheable
{
    public string CacheKey => $"asteroid:{Id}";
    public TimeSpan? CacheDuration => TimeSpan.FromMinutes(30);
}
