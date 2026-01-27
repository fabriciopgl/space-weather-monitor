using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SpaceMonitor.Application.Integrations.OpenNotify;
using SpaceMonitor.Core.Results;
using SpaceMonitor.Infrastructure.ExternalClients.OpenNotify.Dtos;

namespace SpaceMonitor.Infrastructure.ExternalClients.OpenNotify;

public class OpenNotifyClient : IOpenNotifyClient
{
    private readonly HttpClient _httpClient;
    private readonly ILogger<OpenNotifyClient> _logger;

    public OpenNotifyClient(HttpClient httpClient, IOptions<OpenNotifySettings> settings, ILogger<OpenNotifyClient> logger)
    {
        _httpClient = httpClient;
        _logger = logger;

        _httpClient.BaseAddress = new Uri(settings.Value.BaseUrl);
    }

    public async Task<Result<IssPositionData>> GetCurrentPositionAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<IssPositionApiResponse>("/iss-now.json", cancellationToken);
            if (response is null || response.Message != "success")
            {
                return Result.Failure<IssPositionData>(
                    Error.ExternalService("OpenNotify", "Failed to get ISS position"));
            }

            var latitude = double.TryParse(response.IssPosition.Latitude, out var lat) ? lat : 0;
            var longitude = double.TryParse(response.IssPosition.Longitude, out var lon) ? lon : 0;
            var timestamp = DateTimeOffset.FromUnixTimeSeconds(response.Timestamp).UtcDateTime;

            return Result.Success(new IssPositionData(latitude, longitude, timestamp));
        }
        catch (HttpRequestException ex)
        {
            _logger.LogError(ex, "HTTP request error calling Open Notify API");
            return Result.Failure<IssPositionData>(Error.ExternalService("OpenNotify", ex.Message));
        }
        catch (TaskCanceledException ex) when (ex.CancellationToken != cancellationToken)
        {
            _logger.LogError(ex, "Timeout calling Open Notify API");
            return Result.Failure<IssPositionData>(Error.ExternalService("OpenNotify", "Request timed out"));
        }
    }
}
