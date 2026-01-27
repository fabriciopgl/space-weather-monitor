using MediatR;
using SpaceMonitor.Application.Common.Behaviors;
using SpaceMonitor.Application.Features.SpaceWeather.Dtos;
using SpaceMonitor.Core.Results;

namespace SpaceMonitor.Application.Features.SpaceWeather.Queries.GetRecentCMEs;

public record GetRecentCMEsQuery(int Days = 7, int Page = 1, int PageSize = 20) : IRequest<Result<PaginatedCMEResponse>>, ICacheable
{
    public string CacheKey => $"cmes:{Days}:{Page}:{PageSize}";
    public TimeSpan? CacheDuration => TimeSpan.FromMinutes(15);
}