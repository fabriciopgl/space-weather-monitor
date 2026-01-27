using System;

namespace SpaceMonitor.Core.Primitives;

public static class ApodTimeZone
{
    public static TimeZoneInfo GetApodTimeZone()
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById("America/New_York");
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.FindSystemTimeZoneById("Eastern Standard Time");
        }
    }
}