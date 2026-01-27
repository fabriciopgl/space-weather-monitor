using MediatR;
using SpaceMonitor.Application.Features.UserProfile.Dtos;
using SpaceMonitor.Core.Results;

namespace SpaceMonitor.Application.Features.UserProfile.Queries.GetUserProfile;

public record GetUserProfileQuery : IRequest<Result<UserProfileResponse>>;