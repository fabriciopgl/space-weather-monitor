using MediatR;
using SpaceMonitor.Application.Features.Authentication.DTOs;
using SpaceMonitor.Core.Results;

namespace SpaceMonitor.Application.Features.UserProfile.Commands.RegisterUser;

public record RegisterUserCommand(
    string Email,
    string Password,
    string? DisplayName
) : IRequest<Result<AuthResponse>>;