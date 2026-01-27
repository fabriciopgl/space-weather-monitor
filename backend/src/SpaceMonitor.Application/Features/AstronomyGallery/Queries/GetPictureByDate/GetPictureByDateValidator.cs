using FluentValidation;
using SpaceMonitor.Core.Primitives;

namespace SpaceMonitor.Application.Features.AstronomyGallery.Queries.GetPictureByDate;

public class GetPictureByDateValidator : AbstractValidator<GetPictureByDateQuery>
{
    public GetPictureByDateValidator(IDateTimeProvider dateTimeProvider)
    {
        var apodToday = dateTimeProvider.TodayIn(ApodTimeZone.GetApodTimeZone());

        RuleFor(x => x.Date)
            .NotEmpty()
            .WithMessage("Date is required")
            .LessThanOrEqualTo(apodToday)
            .WithMessage("Date cannot be in the future")
            .GreaterThanOrEqualTo(new DateOnly(1995, 6, 16))
            .WithMessage("APOD started on June 16, 1995");
    }
}
