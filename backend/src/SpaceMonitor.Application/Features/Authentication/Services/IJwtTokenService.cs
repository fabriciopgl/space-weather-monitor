using SpaceMonitor.Application.Features.UserProfile.Domain;

namespace SpaceMonitor.Application.Features.Authentication.Services;

public interface IJwtTokenService
{
    string GenerateToken(User user);
    int GetExpirationMinutes();
}