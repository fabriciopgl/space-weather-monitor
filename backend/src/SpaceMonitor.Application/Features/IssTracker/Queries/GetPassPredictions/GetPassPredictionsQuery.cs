using MediatR;
using SpaceMonitor.Application.Features.IssTracker.Dtos;
using SpaceMonitor.Core.Results;

namespace SpaceMonitor.Application.Features.IssTracker.Queries.GetPassPredictions;

public record GetPassPredictionsQuery(
    double Latitude,
    double Longitude,
    double? Altitude = null
) : IRequest<Result<IssPassPredictionsResponse>>;
