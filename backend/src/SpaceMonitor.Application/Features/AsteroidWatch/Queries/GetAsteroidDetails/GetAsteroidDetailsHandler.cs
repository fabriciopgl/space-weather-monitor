using MediatR;
using Microsoft.EntityFrameworkCore;
using SpaceMonitor.Application.Common.Interfaces;
using SpaceMonitor.Application.Features.AsteroidWatch.Domain;
using SpaceMonitor.Application.Features.AsteroidWatch.Dtos;
using SpaceMonitor.Application.Integrations.NasaNeo;
using SpaceMonitor.Core.Primitives;
using SpaceMonitor.Core.Results;

namespace SpaceMonitor.Application.Features.AsteroidWatch.Queries.GetAsteroidDetails;

public class GetAsteroidDetailsHandler(IApplicationDbContext context, INasaNeoClient neoClient, IDateTimeProvider dateTimeProvider) 
    : IRequestHandler<GetAsteroidDetailsQuery, Result<AsteroidDetailResponse>>
{
    public async Task<Result<AsteroidDetailResponse>> Handle(GetAsteroidDetailsQuery request, CancellationToken cancellationToken)
    {
        Asteroid? asteroid = null;

        if (Guid.TryParse(request.Id, out var guid))
        {
            asteroid = await context.Asteroids
                .AsNoTracking()
                .Include(a => a.CloseApproaches)
                .FirstOrDefaultAsync(a => a.Id == guid, cancellationToken);
        }

        asteroid ??= await context.Asteroids
            .AsNoTracking()
            .Include(a => a.CloseApproaches)
            .FirstOrDefaultAsync(a => a.NeoReferenceId == request.Id, cancellationToken);

        if (asteroid is not null)
            return Result.Success(MapToResponse(asteroid));

        var neoResult = await neoClient.GetAsteroidByIdAsync(request.Id, cancellationToken);
        if (neoResult.IsFailure)
            return Result.Failure<AsteroidDetailResponse>(neoResult.Error);

        var data = neoResult.Value;
        var now = dateTimeProvider.UtcNow;

        asteroid = new Domain.Asteroid
        {
            Id = Guid.NewGuid(),
            NeoReferenceId = data.NeoReferenceId,
            Name = data.Name,
            EstimatedDiameterMinKm = data.EstimatedDiameterMinKm,
            EstimatedDiameterMaxKm = data.EstimatedDiameterMaxKm,
            IsPotentiallyHazardous = data.IsPotentiallyHazardous,
            IsSentryObject = data.IsSentryObject,
            NasaJplUrl = data.NasaJplUrl,
            CreatedAt = now,
            CloseApproaches = [.. data.CloseApproaches.Select(ca => new Domain.CloseApproach
            {
                Id = Guid.NewGuid(),
                CloseApproachDate = ca.CloseApproachDate,
                RelativeVelocityKmPerSecond = ca.RelativeVelocityKmPerSecond,
                RelativeVelocityKmPerHour = ca.RelativeVelocityKmPerHour,
                MissDistanceKm = ca.MissDistanceKm,
                MissDistanceLunar = ca.MissDistanceLunar,
                OrbitingBody = ca.OrbitingBody
            })]
        };

        context.Asteroids.Add(asteroid);
        await context.SaveChangesAsync(cancellationToken);

        return Result.Success(MapToResponse(asteroid));
    }

    private static AsteroidDetailResponse MapToResponse(Domain.Asteroid asteroid) =>
        new(
            asteroid.Id,
            asteroid.NeoReferenceId,
            asteroid.Name,
            asteroid.EstimatedDiameterMinKm,
            asteroid.EstimatedDiameterMaxKm,
            asteroid.IsPotentiallyHazardous,
            asteroid.IsSentryObject,
            asteroid.NasaJplUrl,
            [.. asteroid.CloseApproaches
                .OrderBy(ca => ca.CloseApproachDate)
                .Select(ca => new CloseApproachResponse(
                    ca.CloseApproachDate,
                    ca.RelativeVelocityKmPerHour,
                    ca.MissDistanceKm,
                    ca.MissDistanceLunar,
                    ca.OrbitingBody
                ))]
        );
}
