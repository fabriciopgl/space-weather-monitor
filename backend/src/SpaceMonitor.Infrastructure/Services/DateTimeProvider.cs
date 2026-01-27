using SpaceMonitor.Core.Primitives;

namespace SpaceMonitor.Infrastructure.Services;

public class DateTimeProvider : IDateTimeProvider
{
    public DateTime UtcNow => DateTime.UtcNow;
    public DateOnly Today => TodayIn(TimeZoneInfo.Utc);

    public DateOnly TodayIn(TimeZoneInfo timeZone)
    {
        var local = TimeZoneInfo.ConvertTimeFromUtc(UtcNow, timeZone);
        return DateOnly.FromDateTime(local);
    }
}