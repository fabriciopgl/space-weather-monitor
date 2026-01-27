using MediatR;
using SpaceMonitor.Application.Features.UserProfile.Dtos;
using SpaceMonitor.Core.Results;

namespace SpaceMonitor.Application.Features.UserProfile.Commands.AddSavedLocation;

public record AddSavedLocationCommand(
    string Name,
    double Latitude,
    double Longitude,
    double? Altitude
) : IRequest<Result<SavedLocationResponse>>;