using MediatR;
using Microsoft.EntityFrameworkCore;
using SpaceMonitor.Application.Common.Interfaces;
using SpaceMonitor.Application.Features.AsteroidWatch.Dtos;
using SpaceMonitor.Core.Primitives;
using SpaceMonitor.Core.Results;

namespace SpaceMonitor.Application.Features.AsteroidWatch.Queries.GetHazardousAsteroids;

public class GetHazardousAsteroidsHandler(IApplicationDbContext context,  IDateTimeProvider dateTimeProvider) 
    : IRequestHandler<GetHazardousAsteroidsQuery, Result<PaginatedAsteroidResponse>>
{
    public async Task<Result<PaginatedAsteroidResponse>> Handle(GetHazardousAsteroidsQuery request, CancellationToken cancellationToken)
    {
        var now = dateTimeProvider.UtcNow;
        var endDate = now.AddDays(request.Days);

        var query = context.Asteroids
            .AsNoTracking()
            .Include(a => a.CloseApproaches)
            .Where(a => a.IsPotentiallyHazardous)
            .Where(a => a.CloseApproaches.Any(ca =>
                ca.CloseApproachDate >= now && ca.CloseApproachDate <= endDate));

        var totalCount = await query.CountAsync(cancellationToken);

        var asteroids = await query
            .OrderBy(a => a.CloseApproaches
                .Where(ca => ca.CloseApproachDate >= now && ca.CloseApproachDate <= endDate)
                .Min(ca => ca.MissDistanceKm))
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        var items = asteroids.Select(a =>
        {
            var nextApproach = a.CloseApproaches
                .Where(ca => ca.CloseApproachDate >= now)
                .OrderBy(ca => ca.CloseApproachDate)
                .First();

            return new AsteroidSummaryResponse(
                a.Id,
                a.NeoReferenceId,
                a.Name,
                a.EstimatedDiameterMinKm,
                a.EstimatedDiameterMaxKm,
                a.IsPotentiallyHazardous,
                nextApproach.CloseApproachDate,
                nextApproach.MissDistanceKm
            );
        }).ToList();

        var totalPages = (int)Math.Ceiling((double)totalCount / request.PageSize);

        return Result.Success(new PaginatedAsteroidResponse(
            items,
            totalCount,
            request.Page,
            request.PageSize,
            totalPages
        ));
    }
}
