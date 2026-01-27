using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SpaceMonitor.Core.Results;

namespace SpaceMonitor.Infrastructure.ExternalClients.Nasa;

public abstract class NasaHttpClientBase
{
    protected readonly HttpClient HttpClient;
    protected readonly NasaApiSettings Settings;
    protected readonly ILogger Logger;

    protected static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
    };

    protected NasaHttpClientBase(HttpClient httpClient, IOptions<NasaApiSettings> settings, ILogger logger)
    {
        HttpClient = httpClient;
        Settings = settings.Value;
        Logger = logger;

        HttpClient.BaseAddress = new Uri(Settings.BaseUrl);
    }

    protected string AppendApiKey(string url)
    {
        var separator = url.Contains('?') ? "&" : "?";
        return $"{url}{separator}api_key={Settings.ApiKey}";
    }

    protected async Task<Result<T>> GetAsync<T>(string url, CancellationToken cancellationToken)
    {
        try
        {
            var response = await HttpClient.GetAsync(AppendApiKey(url), cancellationToken);
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
                Logger.LogError("NASA API error: {StatusCode} - {Content}", response.StatusCode, errorContent);
                return Result.Failure<T>(Error.ExternalService("NasaApi", $"API returned {response.StatusCode}"));
            }

            var result = await response.Content.ReadFromJsonAsync<T>(JsonOptions, cancellationToken);
            if (result is null)
            {
                return Result.Failure<T>(Error.ExternalService("NasaApi", "Failed to deserialize response"));
            }

            return Result.Success(result);
        }
        catch (HttpRequestException ex)
        {
            Logger.LogError(ex, "HTTP request error calling NASA API");
            return Result.Failure<T>(Error.ExternalService("NasaApi", ex.Message));
        }
        catch (TaskCanceledException ex) when (ex.CancellationToken != cancellationToken)
        {
            Logger.LogError(ex, "Timeout calling NASA API");
            return Result.Failure<T>(Error.ExternalService("NasaApi", "Request timed out"));
        }
        catch (JsonException ex)
        {
            Logger.LogError(ex, "JSON deserialization error from NASA API");
            return Result.Failure<T>(Error.ExternalService("NasaApi", "Failed to parse response"));
        }
    }
}
