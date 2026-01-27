using MediatR;
using SpaceMonitor.Application.Common.Interfaces;
using SpaceMonitor.Application.Features.UserProfile.Domain;
using SpaceMonitor.Application.Features.UserProfile.Dtos;
using SpaceMonitor.Core.Results;

namespace SpaceMonitor.Application.Features.UserProfile.Commands.AddSavedLocation;

public class AddSavedLocationHandler(IApplicationDbContext context, ICurrentUserService currentUserService) 
    : IRequestHandler<AddSavedLocationCommand, Result<SavedLocationResponse>>
{
    public async Task<Result<SavedLocationResponse>> Handle(AddSavedLocationCommand request, CancellationToken cancellationToken)
    {
        if (!currentUserService.UserId.HasValue)
            return Result.Failure<SavedLocationResponse>(Error.Unauthorized());

        var location = new SavedLocation
        {
            Id = Guid.NewGuid(),
            UserId = currentUserService.UserId.Value,
            Name = request.Name,
            Latitude = request.Latitude,
            Longitude = request.Longitude,
            Altitude = request.Altitude
        };

        context.SavedLocations.Add(location);
        await context.SaveChangesAsync(cancellationToken);

        return Result.Success(new SavedLocationResponse(
            location.Id,
            location.Name,
            location.Latitude,
            location.Longitude,
            location.Altitude
        ));
    }
}
