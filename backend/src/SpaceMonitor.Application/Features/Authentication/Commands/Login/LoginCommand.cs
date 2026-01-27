using MediatR;
using SpaceMonitor.Application.Features.Authentication.DTOs;
using SpaceMonitor.Core.Results;

namespace SpaceMonitor.Application.Features.Authentication.Commands.Login;

public record LoginCommand(
    string Email,
    string Password
) : IRequest<Result<AuthResponse>>;
