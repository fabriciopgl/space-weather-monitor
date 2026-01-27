using MediatR;
using SpaceMonitor.Application.Features.IssTracker.Dtos;
using SpaceMonitor.Core.Results;

namespace SpaceMonitor.Application.Features.IssTracker.Queries.GetCurrentPosition;

public record GetCurrentPositionQuery : IRequest<Result<IssPositionResponse>>;