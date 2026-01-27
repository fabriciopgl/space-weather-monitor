namespace SpaceMonitor.Core.Primitives;

public interface IDateTimeProvider
{
    DateTime UtcNow { get; }
    DateOnly Today { get; }
    DateOnly TodayIn(TimeZoneInfo timeZone);
}