using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SpaceMonitor.Application.Integrations.NasaNeo;
using SpaceMonitor.Core.Results;
using SpaceMonitor.Infrastructure.ExternalClients.Nasa.Dtos;

namespace SpaceMonitor.Infrastructure.ExternalClients.Nasa;

public class NasaNeoClient(HttpClient httpClient, IOptions<NasaApiSettings> settings, ILogger<NasaNeoClient> logger) 
    : NasaHttpClientBase(httpClient, settings, logger), INasaNeoClient
{
    public async Task<Result<IReadOnlyList<AsteroidData>>> GetAsteroidsFeedAsync(DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken = default)
    {
        var result = await GetAsync<NasaNeoFeedResponse>($"/neo/rest/v1/feed?start_date={startDate:yyyy-MM-dd}&end_date={endDate:yyyy-MM-dd}", cancellationToken);
        return result.Match(
            onSuccess: response =>
            {
                var asteroids = response.NearEarthObjects
                    .SelectMany(kvp => kvp.Value)
                    .Select(MapToAsteroidData)
                    .ToList();

                return Result.Success<IReadOnlyList<AsteroidData>>(asteroids);
            },
            onFailure: error => Result.Failure<IReadOnlyList<AsteroidData>>(error)
        );
    }

    public async Task<Result<AsteroidData>> GetAsteroidByIdAsync(string neoReferenceId, CancellationToken cancellationToken = default)
    {
        var result = await GetAsync<NasaNeoApiResponse>($"/neo/rest/v1/neo/{neoReferenceId}", cancellationToken);
        return result.Match(
            onSuccess: response => Result.Success(MapToAsteroidData(response)),
            onFailure: error => Result.Failure<AsteroidData>(error)
        );
    }

    private static AsteroidData MapToAsteroidData(NasaNeoApiResponse response)
    {
        return new AsteroidData(
            response.NeoReferenceId,
            response.Name,
            response.EstimatedDiameter.Kilometers.EstimatedDiameterMin,
            response.EstimatedDiameter.Kilometers.EstimatedDiameterMax,
            response.IsPotentiallyHazardousAsteroid,
            response.IsSentryObject,
            response.NasaJplUrl,
            response.CloseApproachData.Select(MapToCloseApproachData).ToList()
        );
    }

    private static CloseApproachData MapToCloseApproachData(CloseApproachApiData data)
    {
        var approachDate = DateTimeOffset.FromUnixTimeMilliseconds(data.EpochDateCloseApproach).UtcDateTime;

        return new CloseApproachData(
            approachDate,
            double.TryParse(data.RelativeVelocity.KilometersPerSecond, out var kps) ? kps : 0,
            double.TryParse(data.RelativeVelocity.KilometersPerHour, out var kph) ? kph : 0,
            double.TryParse(data.MissDistance.Kilometers, out var km) ? km : 0,
            double.TryParse(data.MissDistance.Lunar, out var lunar) ? lunar : 0,
            data.OrbitingBody
        );
    }
}
