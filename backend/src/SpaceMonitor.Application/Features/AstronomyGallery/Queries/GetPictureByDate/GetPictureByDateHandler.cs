using MediatR;
using Microsoft.EntityFrameworkCore;
using SpaceMonitor.Application.Common.Interfaces;
using SpaceMonitor.Application.Features.AstronomyGallery.Dtos;
using SpaceMonitor.Application.Integrations.NasaApod;
using SpaceMonitor.Core.Primitives;
using SpaceMonitor.Core.Results;

namespace SpaceMonitor.Application.Features.AstronomyGallery.Queries.GetPictureByDate;

public class GetPictureByDateHandler(IApplicationDbContext context, INasaApodClient apodClient, IDateTimeProvider dateTimeProvider) 
    : IRequestHandler<GetPictureByDateQuery, Result<AstronomyPictureResponse>>
{
    private readonly IApplicationDbContext _context = context;
    private readonly INasaApodClient _apodClient = apodClient;
    private readonly IDateTimeProvider _dateTimeProvider = dateTimeProvider;

    public async Task<Result<AstronomyPictureResponse>> Handle(GetPictureByDateQuery request, CancellationToken cancellationToken)
    {
        var picture = await _context.AstronomyPictures
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Date == request.Date, cancellationToken);

        if (picture is not null)
            return Result.Success(MapToResponse(picture));

        var apodResult = await _apodClient.GetApodByDateAsync(request.Date, cancellationToken);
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
            CreatedAt = _dateTimeProvider.UtcNow
        };

        _context.AstronomyPictures.Add(newPicture);
        await _context.SaveChangesAsync(cancellationToken);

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
