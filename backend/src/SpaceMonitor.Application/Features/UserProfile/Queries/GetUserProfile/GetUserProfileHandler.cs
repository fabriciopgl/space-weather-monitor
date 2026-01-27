using MediatR;
using Microsoft.EntityFrameworkCore;
using SpaceMonitor.Application.Common.Interfaces;
using SpaceMonitor.Application.Features.UserProfile.Dtos;
using SpaceMonitor.Core.Results;

namespace SpaceMonitor.Application.Features.UserProfile.Queries.GetUserProfile;

public class GetUserProfileHandler(IApplicationDbContext context, ICurrentUserService currentUserService) 
    : IRequestHandler<GetUserProfileQuery, Result<UserProfileResponse>>
{
    public async Task<Result<UserProfileResponse>> Handle(GetUserProfileQuery request, CancellationToken cancellationToken)
    {
        if (!currentUserService.UserId.HasValue)
            return Result.Failure<UserProfileResponse>(Error.Unauthorized());

        var user = await context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == currentUserService.UserId.Value, cancellationToken);

        if (user is null)
            return Result.Failure<UserProfileResponse>(Error.NotFound("User", currentUserService.UserId.Value));

        return Result.Success(new UserProfileResponse(
            user.Id,
            user.Email,
            user.DisplayName,
            user.CreatedAt
        ));
    }
}