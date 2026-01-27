namespace SpaceMonitor.Application.Features.SpaceWeather.Dtos;

public record SpaceWeatherSummaryResponse(
    int TotalFlaresLast7Days,
    int TotalCMEsLast7Days,
    string? MostRecentFlareClass,
    DateTime? MostRecentFlareTime,
    DateTime? MostRecentCMETime
);