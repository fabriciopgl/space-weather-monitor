using MediatR;
using SpaceMonitor.Core.Results;

namespace SpaceMonitor.Application.Features.UserProfile.Commands.RemoveSavedLocation;

public record RemoveSavedLocationCommand(Guid LocationId) : IRequest<Result>;