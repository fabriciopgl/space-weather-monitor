using MediatR;
using Microsoft.AspNetCore.Mvc;
using SpaceMonitor.Application.Features.SpaceWeather.Dtos;
using SpaceMonitor.Application.Features.SpaceWeather.Queries.GetRecentCMEs;
using SpaceMonitor.Application.Features.SpaceWeather.Queries.GetRecentSolarFlares;
using SpaceMonitor.Application.Features.SpaceWeather.Queries.GetSpaceWeatherSummary;

namespace SpaceMonitor.WebApi.Controllers;

[ApiController]
[Route("api/space-weather")]
[Produces("application/json")]
public class SpaceWeatherController(IMediator mediator) : ControllerBase
{

    /// <summary>
    /// Get space weather summary
    /// </summary>
    [HttpGet("summary")]
    [ProducesResponseType(typeof(SpaceWeatherSummaryResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetSummary(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetSpaceWeatherSummaryQuery(), cancellationToken);

        return result.Match<IActionResult>(
            onSuccess: Ok,
            onFailure: error => BadRequest(new { error = error.Message })
        );
    }

    /// <summary>
    /// Get recent solar flares
    /// </summary>
    [HttpGet("flares")]
    [ProducesResponseType(typeof(PaginatedSolarFlareResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRecentFlares([FromQuery] int days = 7, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
    {
        var query = new GetRecentSolarFlaresQuery(days, page, pageSize);
        var result = await mediator.Send(query, cancellationToken);

        return result.Match<IActionResult>(
            onSuccess: Ok,
            onFailure: error => BadRequest(new { error = error.Message })
        );
    }

    /// <summary>
    /// Get recent coronal mass ejections
    /// </summary>
    [HttpGet("cme")]
    [ProducesResponseType(typeof(PaginatedCMEResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetRecentCMEs([FromQuery] int days = 7, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, CancellationToken cancellationToken = default)
    {
        var query = new GetRecentCMEsQuery(days, page, pageSize);
        var result = await mediator.Send(query, cancellationToken);

        return result.Match<IActionResult>(
            onSuccess: Ok,
            onFailure: error => BadRequest(new { error = error.Message })
        );
    }
}
