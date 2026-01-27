using MediatR;
using Microsoft.EntityFrameworkCore;
using SpaceMonitor.Application.Common.Interfaces;
using SpaceMonitor.Core.Results;

namespace SpaceMonitor.Application.Features.UserProfile.Commands.RemoveSavedLocation;

public class RemoveSavedLocationHandler(IApplicationDbContext context, ICurrentUserService currentUserService) : IRequestHandler<RemoveSavedLocationCommand, Result>
{
    public async Task<Result> Handle(RemoveSavedLocationCommand request, CancellationToken cancellationToken)
    {
        if (!currentUserService.UserId.HasValue)
            return Result.Failure(Error.Unauthorized());

        var location = await context.SavedLocations
            .FirstOrDefaultAsync(l =>
                l.Id == request.LocationId &&
                l.UserId == currentUserService.UserId.Value,
                cancellationToken);

        if (location is null)
            return Result.Failure(Error.NotFound("SavedLocation", request.LocationId));

        context.SavedLocations.Remove(location);
        await context.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }
}