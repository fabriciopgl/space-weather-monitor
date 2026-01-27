using MediatR;
using Microsoft.Extensions.Caching.Memory;
using SpaceMonitor.Application.Features.IssTracker.Dtos;
using SpaceMonitor.Application.Integrations.OpenNotify;
using SpaceMonitor.Core.Results;

namespace SpaceMonitor.Application.Features.IssTracker.Queries.GetCurrentPosition;

public class GetCurrentPositionHandler(IMemoryCache memoryCache, IOpenNotifyClient openNotifyClient) : IRequestHandler<GetCurrentPositionQuery, Result<IssPositionResponse>>
{
    private const string CacheKey = "iss:current-position";

    public async Task<Result<IssPositionResponse>> Handle(GetCurrentPositionQuery request, CancellationToken cancellationToken)
    {
        if (memoryCache.TryGetValue<IssPositionResponse>(CacheKey, out var cachedPosition) && cachedPosition is not null)
            return Result.Success(cachedPosition);

        var result = await openNotifyClient.GetCurrentPositionAsync(cancellationToken);
        if (result.IsFailure)
            return Result.Failure<IssPositionResponse>(result.Error);

        var position = new IssPositionResponse(
            result.Value.Latitude,
            result.Value.Longitude,
            result.Value.Timestamp
        );

        memoryCache.Set(CacheKey, position, TimeSpan.FromSeconds(10));

        return Result.Success(position);
    }
}