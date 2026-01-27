using FluentValidation;

namespace SpaceMonitor.Application.Features.UserProfile.Commands.AddSavedLocation;

public class AddSavedLocationValidator : AbstractValidator<AddSavedLocationCommand>
{
    public AddSavedLocationValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .WithMessage("Name is required")
            .MaximumLength(100)
            .WithMessage("Name must not exceed 100 characters");

        RuleFor(x => x.Latitude)
            .InclusiveBetween(-90, 90)
            .WithMessage("Latitude must be between -90 and 90 degrees");

        RuleFor(x => x.Longitude)
            .InclusiveBetween(-180, 180)
            .WithMessage("Longitude must be between -180 and 180 degrees");

        RuleFor(x => x.Altitude)
            .InclusiveBetween(0, 10000)
            .When(x => x.Altitude.HasValue)
            .WithMessage("Altitude must be between 0 and 10000 meters");
    }
}