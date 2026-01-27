using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SpaceMonitor.Application.Integrations.NasaApod;
using SpaceMonitor.Core.Results;
using SpaceMonitor.Infrastructure.ExternalClients.Nasa.Dtos;

namespace SpaceMonitor.Infrastructure.ExternalClients.Nasa;

public class NasaApodClient(HttpClient httpClient, IOptions<NasaApiSettings> settings, ILogger<NasaApodClient> logger) 
    : NasaHttpClientBase(httpClient, settings, logger), INasaApodClient
{
    public async Task<Result<ApodData>> GetTodaysApodAsync(CancellationToken cancellationToken = default)
    {
        var result = await GetAsync<NasaApodApiResponse>("/planetary/apod", cancellationToken);
        return result.Match(
            onSuccess: response => Result.Success(MapToApodData(response)),
            onFailure: Result.Failure<ApodData>
        );
    }

    public async Task<Result<ApodData>> GetApodByDateAsync(DateOnly date, CancellationToken cancellationToken = default)
    {
        var result = await GetAsync<NasaApodApiResponse>($"/planetary/apod?date={date:yyyy-MM-dd}", cancellationToken);
        return result.Match(
            onSuccess: response => Result.Success(MapToApodData(response)),
            onFailure: Result.Failure<ApodData>
        );
    }

    public async Task<Result<IReadOnlyList<ApodData>>> GetApodRangeAsync(DateOnly startDate, DateOnly endDate, CancellationToken cancellationToken = default)
    {
        var result = await GetAsync<List<NasaApodApiResponse>>($"/planetary/apod?start_date={startDate:yyyy-MM-dd}&end_date={endDate:yyyy-MM-dd}", cancellationToken);
        return result.Match(
            onSuccess: responses => Result.Success<IReadOnlyList<ApodData>>(
                responses.Select(MapToApodData).ToList()),
            onFailure: Result.Failure<IReadOnlyList<ApodData>>
        );
    }

    private static ApodData MapToApodData(NasaApodApiResponse response)
    {
        return new ApodData(
            DateOnly.Parse(response.Date),
            response.Title,
            response.Explanation,
            response.Url,
            response.HdUrl,
            response.MediaType,
            response.Copyright
        );
    }
}