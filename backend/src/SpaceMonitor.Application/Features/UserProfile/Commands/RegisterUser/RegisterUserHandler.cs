using MediatR;
using Microsoft.EntityFrameworkCore;
using SpaceMonitor.Application.Common.Interfaces;
using SpaceMonitor.Application.Features.Authentication.Commands.Login;
using SpaceMonitor.Application.Features.Authentication.DTOs;
using SpaceMonitor.Application.Features.Authentication.Services;
using SpaceMonitor.Application.Features.UserProfile.Domain;
using SpaceMonitor.Application.Features.UserProfile.Dtos;
using SpaceMonitor.Core.Primitives;
using SpaceMonitor.Core.Results;

namespace SpaceMonitor.Application.Features.UserProfile.Commands.RegisterUser;

public class RegisterUserHandler(IApplicationDbContext context, IPasswordHasher passwordHasher, IJwtTokenService jwtTokenService, IDateTimeProvider dateTimeProvider) 
    : IRequestHandler<RegisterUserCommand, Result<AuthResponse>>
{
    public async Task<Result<AuthResponse>> Handle(RegisterUserCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.ToLowerInvariant();

        var existingUser = await context.Users
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Email == normalizedEmail, cancellationToken);

        if (existingUser is not null)
            return Result.Failure<AuthResponse>(Error.Conflict("Email is already registered"));

        var user = new User
        {
            Id = Guid.NewGuid(),
            Email = normalizedEmail,
            PasswordHash = passwordHasher.Hash(request.Password),
            DisplayName = request.DisplayName,
            CreatedAt = dateTimeProvider.UtcNow
        };

        context.Users.Add(user);
        await context.SaveChangesAsync(cancellationToken);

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
