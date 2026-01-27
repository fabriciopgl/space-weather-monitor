using FluentValidation;

namespace SpaceMonitor.Application.Features.AsteroidWatch.Queries.GetUpcomingAsteroids;

public class GetUpcomingAsteroidsValidator : AbstractValidator<GetUpcomingAsteroidsQuery>
{
    public GetUpcomingAsteroidsValidator()
    {
        RuleFor(x => x.Days)
            .InclusiveBetween(1, 30)
            .WithMessage("Days must be between 1 and 30");

        RuleFor(x => x.Page)
            .GreaterThan(0)
            .WithMessage("Page must be greater than 0");

        RuleFor(x => x.PageSize)
            .InclusiveBetween(1, 100)
            .WithMessage("PageSize must be between 1 and 100");
    }
}
