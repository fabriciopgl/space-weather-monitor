using SpaceMonitor.Application.Features.AstronomyGallery.Dtos;
using SpaceMonitor.Application.Features.AsteroidWatch.Dtos;
using SpaceMonitor.Application.Features.IssTracker.Dtos;
using SpaceMonitor.Application.Features.SpaceWeather.Dtos;

namespace SpaceMonitor.Application.Features.Dashboard.Dtos;

public record DashboardSummaryResponse(
    AstronomyPictureResponse? TodaysPicture,
    int UpcomingAsteroidsCount,
    int HazardousAsteroidsCount,
    AsteroidSummaryResponse? NearestAsteroid,
    IssPositionResponse? CurrentIssPosition,
    SpaceWeatherSummaryResponse SpaceWeather
);
