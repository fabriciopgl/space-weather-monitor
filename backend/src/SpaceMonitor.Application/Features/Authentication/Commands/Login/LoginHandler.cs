using MediatR;
using Microsoft.EntityFrameworkCore;
using SpaceMonitor.Application.Common.Interfaces;
using SpaceMonitor.Application.Features.Authentication.DTOs;
using SpaceMonitor.Application.Features.Authentication.Services;
using SpaceMonitor.Application.Features.UserProfile.Dtos;
using SpaceMonitor.Core.Results;

namespace SpaceMonitor.Application.Features.Authentication.Commands.Login;

public class LoginHandler(IApplicationDbContext context, IJwtTokenService jwtTokenService, IPasswordHasher passwordHasher) 
    : IRequestHandler<LoginCommand, Result<AuthResponse>>
{
    public async Task<Result<AuthResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var user = await context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email.Equals(request.Email, StringComparison.InvariantCultureIgnoreCase), cancellationToken);

        if (user is null)
            return Result.Failure<AuthResponse>(Error.Unauthorized("Invalid email or password"));

        if (!passwordHasher.Verify(request.Password, user.PasswordHash))
            return Result.Failure<AuthResponse>(Error.Unauthorized("Invalid email or password"));

        var token = jwtTokenService.GenerateToken(user);

        return Result.Success(new AuthResponse(
            token,
            "Bearer",
            jwtTokenService.GetExpirationMinutes() * 60,
            new UserProfileResponse(
                user.Id,
                user.Email,
                user.DisplayName,
                user.CreatedAt
            )
        ));
    }
}

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string hash);
}
