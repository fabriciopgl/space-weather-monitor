using SpaceMonitor.Application.Features.UserProfile.Dtos;

namespace SpaceMonitor.Application.Features.Authentication.DTOs;

public record AuthResponse(
    string AccessToken,
    string TokenType,
    int ExpiresIn,
    UserProfileResponse User
);