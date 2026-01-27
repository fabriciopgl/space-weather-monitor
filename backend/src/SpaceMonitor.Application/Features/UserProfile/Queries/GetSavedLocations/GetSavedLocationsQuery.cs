using MediatR;
using SpaceMonitor.Application.Features.UserProfile.Dtos;
using SpaceMonitor.Core.Results;

namespace SpaceMonitor.Application.Features.UserProfile.Queries.GetSavedLocations;

public record GetSavedLocationsQuery : IRequest<Result<IReadOnlyList<SavedLocationResponse>>>;