using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using Serilog;
using SpaceMonitor.Application.Common.Interfaces;

namespace SpaceMonitor.Infrastructure.Caching;

public class RedisCacheService(IDistributedCache cache, ILogger logger) : ICacheService
{
    private readonly ILogger _logger = logger.ForContext<RedisCacheService>();
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public async Task<T?> GetAsync<T>(string key, CancellationToken cancellationToken = default)
    {
        try
        {
            var cached = await cache.GetStringAsync(key, cancellationToken);

            if (string.IsNullOrEmpty(cached))
                return default;

            return JsonSerializer.Deserialize<T>(cached, JsonOptions);
        }
        catch (Exception ex)
        {
            _logger.Warning(ex, "Error retrieving cache key {CacheKey}", key);
            return default;
        }
    }

    public async Task SetAsync<T>(string key, T value, TimeSpan? expiration = null, CancellationToken cancellationToken = default)
    {
        try
        {
            var serialized = JsonSerializer.Serialize(value, JsonOptions);

            var options = new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = expiration ?? TimeSpan.FromMinutes(5)
            };

            await cache.SetStringAsync(key, serialized, options, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.Warning(ex, "Error setting cache key {CacheKey}", key);
        }
    }

    public async Task RemoveAsync(string key, CancellationToken cancellationToken = default)
    {
        try
        {
            await cache.RemoveAsync(key, cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.Warning(ex, "Error removing cache key {CacheKey}", key);
        }
    }

    public async Task<T> GetOrCreateAsync<T>(string key, Func<Task<T>> factory, TimeSpan? expiration = null, CancellationToken cancellationToken = default)
    {
        var cached = await GetAsync<T>(key, cancellationToken);
        if (cached is not null)
            return cached;

        var value = await factory();

        await SetAsync(key, value, expiration, cancellationToken);

        return value;
    }
}
