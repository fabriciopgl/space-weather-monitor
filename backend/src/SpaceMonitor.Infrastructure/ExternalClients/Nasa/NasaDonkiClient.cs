using System.Globalization;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SpaceMonitor.Application.Integrations.NasaDonki;
using SpaceMonitor.Core.Results;
using SpaceMonitor.Infrastructure.ExternalClients.Nasa.Dtos;

namespace SpaceMonitor.Infrastructure.ExternalClients.Nasa;

public class NasaDonkiClient(HttpClient httpClient, IOptions<NasaApiSettings> settings, ILogger<NasaDonkiClient> logger) : NasaHttpClientBase(httpClient, settings, logger), INasaDonkiClient
{
    public async Task<Result<IReadOnlyList<SolarFlareData>>> GetSolarFlaresAsync(DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken = default)
    {
        var result = await GetAsync<List<SolarFlareApiResponse>>($"/DONKI/FLR?startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}", cancellationToken);
        return result.Match(
            onSuccess: responses =>
            {
                var flares = responses.Select(MapToSolarFlareData).ToList();
                return Result.Success<IReadOnlyList<SolarFlareData>>(flares);
            },
            onFailure: error => Result.Failure<IReadOnlyList<SolarFlareData>>(error)
        );
    }

    public async Task<Result<IReadOnlyList<CoronalMassEjectionData>>> GetCMEsAsync(DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken = default)
    {
        var result = await GetAsync<List<CmeApiResponse>>($"/DONKI/CME?startDate={startDate:yyyy-MM-dd}&endDate={endDate:yyyy-MM-dd}", cancellationToken);
        return result.Match(
            onSuccess: responses =>
            {
                var cmes = responses.Select(MapToCmeData).ToList();
                return Result.Success<IReadOnlyList<CoronalMassEjectionData>>(cmes);
            },
            onFailure: error => Result.Failure<IReadOnlyList<CoronalMassEjectionData>>(error)
        );
    }

    private static SolarFlareData MapToSolarFlareData(SolarFlareApiResponse response)
    {
        return new SolarFlareData(
            response.FlrId,
            ParseDateTime(response.BeginTime),
            string.IsNullOrEmpty(response.PeakTime) ? null : ParseDateTime(response.PeakTime),
            string.IsNullOrEmpty(response.EndTime) ? null : ParseDateTime(response.EndTime),
            response.ClassType,
            response.SourceLocation,
            response.ActiveRegionNum,
            response.Note,
            response.Link
        );
    }

    private static CoronalMassEjectionData MapToCmeData(CmeApiResponse response)
    {
        var analysis = response.CmeAnalyses?.FirstOrDefault();

        return new CoronalMassEjectionData(
            response.ActivityId,
            ParseDateTime(response.StartTime),
            response.SourceLocation,
            response.ActiveRegionNum,
            response.Note,
            response.Link,
            analysis?.Speed,
            analysis?.HalfAngle,
            analysis?.Latitude,
            analysis?.Longitude
        );
    }

    private static DateTime ParseDateTime(string dateTimeString)
    {
        if (DateTime.TryParse(dateTimeString, CultureInfo.InvariantCulture, DateTimeStyles.AssumeUniversal, out var result))
            return result.ToUniversalTime();

        return DateTime.UtcNow;
    }
}