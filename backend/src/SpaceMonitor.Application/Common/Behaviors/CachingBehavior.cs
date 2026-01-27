using MediatR;
using Microsoft.Extensions.Logging;
using SpaceMonitor.Application.Common.Interfaces;

namespace SpaceMonitor.Application.Common.Behaviors;

public interface ICacheable
{
    string CacheKey { get; }
    TimeSpan? CacheDuration { get; }
}

public class CachingBehavior<TRequest, TResponse>(ICacheService cacheService, ILogger<CachingBehavior<TRequest, TResponse>> logger) 
    : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        if (request is not ICacheable cacheable)
            return await next(cancellationToken);

        var cachedResponse = await cacheService.GetAsync<TResponse>(cacheable.CacheKey, cancellationToken);

        if (cachedResponse is not null)
        {
            logger.LogDebug("Cache hit for key: {CacheKey}", cacheable.CacheKey);
            return cachedResponse;
        }

        logger.LogDebug("Cache miss for key: {CacheKey}", cacheable.CacheKey);

        var response = await next(cancellationToken);

        await cacheService.SetAsync(
            cacheable.CacheKey,
            response,
            cacheable.CacheDuration,
            cancellationToken);

        return response;
    }
}
