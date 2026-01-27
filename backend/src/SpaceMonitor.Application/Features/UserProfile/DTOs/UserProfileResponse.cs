namespace SpaceMonitor.Application.Features.UserProfile.Dtos;

public record UserProfileResponse(
    Guid Id,
    string Email,
    string? DisplayName,
    DateTime CreatedAt
);