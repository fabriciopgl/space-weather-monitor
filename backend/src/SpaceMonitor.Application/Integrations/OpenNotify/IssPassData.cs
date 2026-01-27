namespace SpaceMonitor.Application.Integrations.OpenNotify;

public record IssPassData(
    DateTime RiseTime,
    int DurationSeconds
);