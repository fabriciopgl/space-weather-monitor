using MediatR;
using Microsoft.EntityFrameworkCore;
using SpaceMonitor.Application.Common.Interfaces;
using SpaceMonitor.Application.Features.UserProfile.Dtos;
using SpaceMonitor.Core.Results;

namespace SpaceMonitor.Application.Features.UserProfile.Queries.GetSavedLocations;

public class GetSavedLocationsHandler(IApplicationDbContext context, ICurrentUserService currentUserService) 
    : IRequestHandler<GetSavedLocationsQuery, Result<IReadOnlyList<SavedLocationResponse>>>
{
    public async Task<Result<IReadOnlyList<SavedLocationResponse>>> Handle(GetSavedLocationsQuery request, CancellationToken cancellationToken)
    {
        if (!currentUserService.UserId.HasValue)
            return Result.Failure<IReadOnlyList<SavedLocationResponse>>(Error.Unauthorized());

        var locations = await context.SavedLocations
            .AsNoTracking()
            .Where(l => l.UserId == currentUserService.UserId.Value)
            .Select(l => new SavedLocationResponse(
                l.Id,
                l.Name,
                l.Latitude,
                l.Longitude,
                l.Altitude
            ))
            .ToListAsync(cancellationToken);

        return Result.Success<IReadOnlyList<SavedLocationResponse>>(locations);
    }
}