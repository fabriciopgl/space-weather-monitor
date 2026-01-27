using MediatR;
using Microsoft.AspNetCore.Mvc;
using SpaceMonitor.Application.Features.Dashboard.Dtos;
using SpaceMonitor.Application.Features.Dashboard.Queries.GetDashboardSummary;

namespace SpaceMonitor.WebApi.Controllers;

[ApiController]
[Route("api/dashboard")]
[Produces("application/json")]
public class DashboardController(IMediator mediator) : ControllerBase
{

    /// <summary>
    /// Get dashboard summary with aggregated data from all features
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(DashboardSummaryResponse), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDashboardSummary(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetDashboardSummaryQuery(), cancellationToken);

        return result.Match<IActionResult>(
            onSuccess: Ok,
            onFailure: error => BadRequest(new { error = error.Message })
        );
    }
}
