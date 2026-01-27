namespace SpaceMonitor.Application.Features.IssTracker.Dtos;

public record IssPassResponse(
    DateTime RiseTime,
    int DurationSeconds
);

public record IssPassPredictionsResponse(
    double Latitude,
    double Longitude,
    IReadOnlyList<IssPassResponse> Passes
);