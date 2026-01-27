using MediatR;
using SpaceMonitor.Application.Features.IssTracker.Dtos;
using SpaceMonitor.Core.Primitives;
using SpaceMonitor.Core.Results;

namespace SpaceMonitor.Application.Features.IssTracker.Queries.GetPassPredictions;

public class GetPassPredictionsHandler(IDateTimeProvider dateTimeProvider) : IRequestHandler<GetPassPredictionsQuery, Result<IssPassPredictionsResponse>>
{
    public Task<Result<IssPassPredictionsResponse>> Handle(GetPassPredictionsQuery request, CancellationToken cancellationToken)
    {
        // ISS pass prediction based on orbital period calculation
        // ISS completes an orbit every ~92 minutes and is visible when passing overhead
        // This is a simplified calculation for demonstration purposes

        var now = dateTimeProvider.UtcNow;
        var passes = new List<IssPassResponse>();

        // Calculate approximate next passes based on ISS orbital characteristics
        // ISS orbital period is approximately 92.68 minutes
        const double orbitalPeriodMinutes = 92.68;

        // Generate predictions for the next 5 passes
        for (int i = 0; i < 5; i++)
        {
            // Simplified: assume passes occur roughly every 1.5 orbital periods for a given location
            var nextPassTime = now.AddMinutes((i + 1) * orbitalPeriodMinutes * 1.5);

            // Duration varies based on pass geometry (typically 1-6 minutes)
            var duration = CalculatePassDuration(request.Latitude, i);

            passes.Add(new IssPassResponse(nextPassTime, duration));
        }

        var response = new IssPassPredictionsResponse(
            request.Latitude,
            request.Longitude,
            passes
        );

        return Task.FromResult(Result.Success(response));
    }

    private static int CalculatePassDuration(double latitude, int passIndex)
    {
        // Simplified duration calculation
        // Higher latitudes tend to have longer passes
        var baseDuration = 180 + (int)(Math.Abs(latitude) * 2);
        var variation = (passIndex % 3) * 30;
        return Math.Min(360, baseDuration + variation);
    }
}
