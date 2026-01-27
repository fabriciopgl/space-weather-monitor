using MediatR;
using SpaceMonitor.Application.Common.Behaviors;
using SpaceMonitor.Application.Features.Dashboard.Dtos;
using SpaceMonitor.Core.Results;

namespace SpaceMonitor.Application.Features.Dashboard.Queries.GetDashboardSummary;

public record GetDashboardSummaryQuery : IRequest<Result<DashboardSummaryResponse>>, ICacheable
{
    public string CacheKey => "dashboard:summary";
    public TimeSpan? CacheDuration => TimeSpan.FromMinutes(1);
}