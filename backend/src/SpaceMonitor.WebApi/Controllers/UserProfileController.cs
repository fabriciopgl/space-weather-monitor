using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SpaceMonitor.Application.Features.UserProfile.Commands.AddSavedLocation;
using SpaceMonitor.Application.Features.UserProfile.Commands.RemoveSavedLocation;
using SpaceMonitor.Application.Features.UserProfile.Dtos;
using SpaceMonitor.Application.Features.UserProfile.Queries.GetSavedLocations;
using SpaceMonitor.Application.Features.UserProfile.Queries.GetUserProfile;

namespace SpaceMonitor.WebApi.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
[Produces("application/json")]
public class UserProfileController(IMediator mediator) : ControllerBase
{

    /// <summary>
    /// Get current user's profile
    /// </summary>
    [HttpGet("me")]
    [ProducesResponseType(typeof(UserProfileResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetProfile(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetUserProfileQuery(), cancellationToken);

        return result.Match<IActionResult>(
            onSuccess: Ok,
            onFailure: error => error.Code switch
            {
                "Unauthorized.Error" => Unauthorized(new { error = error.Message }),
                _ => NotFound(new { error = error.Message })
            }
        );
    }

    /// <summary>
    /// Get user's saved locations
    /// </summary>
    [HttpGet("me/locations")]
    [ProducesResponseType(typeof(IReadOnlyList<SavedLocationResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> GetSavedLocations(CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new GetSavedLocationsQuery(), cancellationToken);

        return result.Match<IActionResult>(
            onSuccess: Ok,
            onFailure: error => Unauthorized(new { error = error.Message })
        );
    }

    /// <summary>
    /// Add a saved location
    /// </summary>
    [HttpPost("me/locations")]
    [ProducesResponseType(typeof(SavedLocationResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> AddSavedLocation([FromBody] AddSavedLocationRequest request, CancellationToken cancellationToken)
    {
        var command = new AddSavedLocationCommand(
            request.Name,
            request.Latitude,
            request.Longitude,
            request.Altitude);

        var result = await mediator.Send(command, cancellationToken);

        return result.Match<IActionResult>(
            onSuccess: response => CreatedAtAction(nameof(GetSavedLocations), response),
            onFailure: error => error.Code switch
            {
                "Unauthorized.Error" => Unauthorized(new { error = error.Message }),
                _ => BadRequest(new { error = error.Message })
            }
        );
    }

    /// <summary>
    /// Remove a saved location
    /// </summary>
    [HttpDelete("me/locations/{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> RemoveSavedLocation(Guid id, CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new RemoveSavedLocationCommand(id), cancellationToken);

        if (result.IsSuccess)
            return NoContent();

        return result.Error.Code switch
        {
            "Unauthorized.Error" => Unauthorized(new { error = result.Error.Message }),
            _ => NotFound(new { error = result.Error.Message })
        };
    }
}

public record AddSavedLocationRequest(string Name, double Latitude, double Longitude, double? Altitude);
