using MediatR;
using Microsoft.AspNetCore.Mvc;
using SpaceMonitor.Application.Features.IssTracker.Dtos;
using SpaceMonitor.Application.Features.IssTracker.Queries.GetCurrentPosition;
using SpaceMonitor.Application.Features.IssTracker.Queries.GetPassPredictions;

namespace SpaceMonitor.WebApi.Controllers;

[ApiController]
[Route("api/iss")]
[Produces("application/json")]
public class IssTrackerController(IMediator mediator) : ControllerBase
{

    /// <summary>
    /// Get current ISS position
    /// </summary>
    [HttpGet("position")]
    [ProducesResponseType(typeof(IssPositionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> GetCurrentPosition(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetCurrentPositionQuery(), cancellationToken);

        return result.Match<IActionResult>(
            onSuccess: Ok,
            onFailure: error => StatusCode(503, new { error = error.Message })
        );
    }

    /// <summary>
    /// Get ISS pass predictions for a location
    /// </summary>
    [HttpGet("passes")]
    [ProducesResponseType(typeof(IssPassPredictionsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetPassPredictions(
        [FromQuery] double latitude,
        [FromQuery] double longitude,
        [FromQuery] double? altitude = null,
        CancellationToken cancellationToken = default)
    {
        var query = new GetPassPredictionsQuery(latitude, longitude, altitude);
        var result = await mediator.Send(query, cancellationToken);

        return result.Match<IActionResult>(
            onSuccess: Ok,
            onFailure: error => BadRequest(new { error = error.Message })
        );
    }
}
