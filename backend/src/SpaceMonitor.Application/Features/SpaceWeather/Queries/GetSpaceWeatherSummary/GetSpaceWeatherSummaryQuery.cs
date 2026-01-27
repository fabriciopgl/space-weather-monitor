using MediatR;
using SpaceMonitor.Application.Common.Behaviors;
using SpaceMonitor.Application.Features.SpaceWeather.Dtos;
using SpaceMonitor.Core.Results;

namespace SpaceMonitor.Application.Features.SpaceWeather.Queries.GetSpaceWeatherSummary;

public record GetSpaceWeatherSummaryQuery : IRequest<Result<SpaceWeatherSummaryResponse>>, ICacheable
{
    public string CacheKey => "space-weather:summary";
    public TimeSpan? CacheDuration => TimeSpan.FromMinutes(5);
}