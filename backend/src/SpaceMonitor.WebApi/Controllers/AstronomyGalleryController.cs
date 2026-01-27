using MediatR;
using Microsoft.AspNetCore.Mvc;
using SpaceMonitor.Application.Features.AstronomyGallery.Dtos;
using SpaceMonitor.Application.Features.AstronomyGallery.Queries.GetPictureByDate;
using SpaceMonitor.Application.Features.AstronomyGallery.Queries.GetPictureHistory;
using SpaceMonitor.Application.Features.AstronomyGallery.Queries.GetTodaysPicture;

namespace SpaceMonitor.WebApi.Controllers;

[ApiController]
[Route("api/astronomy-gallery")]
[Produces("application/json")]
public class AstronomyGalleryController(IMediator mediator) : ControllerBase
{
    /// <summary>
    /// Get today's astronomy picture of the day
    /// </summary>
    [HttpGet("today")]
    [ProducesResponseType(typeof(AstronomyPictureResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTodaysPicture(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetTodaysPictureQuery(), cancellationToken);

        return result.Match<IActionResult>(
            onSuccess: response => Ok(response),
            onFailure: error => NotFound(new { error = error.Message })
        );
    }

    /// <summary>
    /// Get astronomy picture for a specific date
    /// </summary>
    [HttpGet("{date}")]
    [ProducesResponseType(typeof(AstronomyPictureResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetPictureByDate(DateOnly date, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetPictureByDateQuery(date), cancellationToken);

        return result.Match<IActionResult>(
            onSuccess: response => Ok(response),
            onFailure: error => error.Code switch
            {
                "Validation.Error" => BadRequest(new { error = error.Message }),
                _ => NotFound(new { error = error.Message })
            }
        );
    }

    /// <summary>
    /// Get paginated history of astronomy pictures
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedAstronomyPictureResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetPictureHistory([FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] DateOnly? startDate = null,
        [FromQuery] DateOnly? endDate = null,
        CancellationToken cancellationToken = default)
    {
        var query = new GetPictureHistoryQuery(page, pageSize, startDate, endDate);
        var result = await mediator.Send(query, cancellationToken);

        return result.Match<IActionResult>(
            onSuccess: response => Ok(response),
            onFailure: error => BadRequest(new { error = error.Message })
        );
    }
}
