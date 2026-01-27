using MediatR;
using Microsoft.AspNetCore.Mvc;
using SpaceMonitor.Application.Features.AsteroidWatch.Dtos;
using SpaceMonitor.Application.Features.AsteroidWatch.Queries.GetAsteroidDetails;
using SpaceMonitor.Application.Features.AsteroidWatch.Queries.GetHazardousAsteroids;
using SpaceMonitor.Application.Features.AsteroidWatch.Queries.GetUpcomingAsteroids;

namespace SpaceMonitor.WebApi.Controllers;

[ApiController]
[Route("api/asteroids")]
[Produces("application/json")]
public class AsteroidWatchController(IMediator mediator) : ControllerBase
{

    /// <summary>
    /// Get upcoming asteroids for the next N days
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedAsteroidResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetUpcomingAsteroids([FromQuery] int days = 7, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
    {
        var query = new GetUpcomingAsteroidsQuery(days, page, pageSize);
        var result = await mediator.Send(query, cancellationToken);

        return result.Match<IActionResult>(
            onSuccess: response => Ok(response),
            onFailure: error => BadRequest(new { error = error.Message })
        );
    }

    /// <summary>
    /// Get potentially hazardous asteroids
    /// </summary>
    [HttpGet("hazardous")]
    [ProducesResponseType(typeof(PaginatedAsteroidResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> GetHazardousAsteroids([FromQuery] int days = 7, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
    {
        var query = new GetHazardousAsteroidsQuery(days, page, pageSize);
        var result = await mediator.Send(query, cancellationToken);

        return result.Match<IActionResult>(
            onSuccess: response => Ok(response),
            onFailure: error => BadRequest(new { error = error.Message })
        );
    }

    /// <summary>
    /// Get asteroid details by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(AsteroidDetailResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetAsteroidDetails(string id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetAsteroidDetailsQuery(id), cancellationToken);

        return result.Match<IActionResult>(
            onSuccess: response => Ok(response),
            onFailure: error => NotFound(new { error = error.Message })
        );
    }
}
