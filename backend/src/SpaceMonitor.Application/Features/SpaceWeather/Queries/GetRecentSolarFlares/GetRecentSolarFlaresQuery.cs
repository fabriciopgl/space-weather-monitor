using MediatR;
using SpaceMonitor.Application.Common.Behaviors;
using SpaceMonitor.Application.Features.SpaceWeather.Dtos;
using SpaceMonitor.Core.Results;

namespace SpaceMonitor.Application.Features.SpaceWeather.Queries.GetRecentSolarFlares;

public record GetRecentSolarFlaresQuery(int Days = 7, int Page = 1, int PageSize = 20) : IRequest<Result<PaginatedSolarFlareResponse>>, ICacheable
{
    public string CacheKey => $"solar-flares:{Days}:{Page}:{PageSize}";
    public TimeSpan? CacheDuration => TimeSpan.FromMinutes(15);
}