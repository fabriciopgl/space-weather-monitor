using MediatR;
using Microsoft.EntityFrameworkCore;
using SpaceMonitor.Application.Common.Interfaces;
using SpaceMonitor.Application.Features.AstronomyGallery.Dtos;
using SpaceMonitor.Application.Integrations.NasaApod;
using SpaceMonitor.Core.Primitives;
using SpaceMonitor.Core.Results;

namespace SpaceMonitor.Application.Features.AstronomyGallery.Queries.GetTodaysPicture;

public class GetTodaysPictureHandler(IApplicationDbContext context, INasaApodClient apodClient, IDateTimeProvider dateTimeProvider) 
    : IRequestHandler<GetTodaysPictureQuery, Result<AstronomyPictureResponse>>
{
    public async Task<Result<AstronomyPictureResponse>> Handle(GetTodaysPictureQuery request, CancellationToken cancellationToken)
    {
        var apodTimeZone = ApodTimeZone.GetApodTimeZone();
        var today = dateTimeProvider.TodayIn(apodTimeZone);

        var picture = await context.AstronomyPictures
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Date == today, cancellationToken);

        if (picture is not null)
            return Result.Success(MapToResponse(picture));

        var apodResult = await apodClient.GetApodByDateAsync(today, cancellationToken);
        if (apodResult.IsFailure)
            return Result.Failure<AstronomyPictureResponse>(apodResult.Error);

        var apodData = apodResult.Value;

        var newPicture = new Domain.AstronomyPicture
        {
            Id = Guid.NewGuid(),
            Date = apodData.Date,
            Title = apodData.Title,
            Explanation = apodData.Explanation,
            Url = apodData.Url,
            HdUrl = apodData.HdUrl ?? string.Empty,
            MediaType = apodData.MediaType,
            Copyright = apodData.Copyright,
            CreatedAt = dateTimeProvider.UtcNow
        };

        context.AstronomyPictures.Add(newPicture);
        await context.SaveChangesAsync(cancellationToken);

        return Result.Success(MapToResponse(newPicture));
    }

    private static AstronomyPictureResponse MapToResponse(Domain.AstronomyPicture picture) =>
        new(
            picture.Id,
            picture.Date,
            picture.Title,
            picture.Explanation,
            picture.Url,
            picture.HdUrl,
            picture.MediaType,
            picture.Copyright
        );
}
