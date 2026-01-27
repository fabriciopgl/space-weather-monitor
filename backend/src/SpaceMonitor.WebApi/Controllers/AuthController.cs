using MediatR;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using SpaceMonitor.Application.Features.Authentication.Commands.Login;
using SpaceMonitor.Application.Features.Authentication.DTOs;
using SpaceMonitor.Application.Features.UserProfile.Commands.RegisterUser;
using SpaceMonitor.WebApi.Configuration;

namespace SpaceMonitor.WebApi.Controllers;

[ApiController]
[Route("api/auth")]
[Produces("application/json")]
[EnableRateLimiting(RateLimitingConfiguration.AuthPolicyName)] // Rate limit mais restritivo para auth
public class AuthController(IMediator mediator) : ControllerBase
{

    /// <summary>
    /// Register a new user
    /// </summary>
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register([FromBody] RegisterUserRequest request, CancellationToken cancellationToken)
    {
        var command = new RegisterUserCommand(request.Email, request.Password, request.DisplayName);
        var result = await mediator.Send(command, cancellationToken);

        return result.Match<IActionResult>(
            onSuccess: response => CreatedAtAction(nameof(Register), response),
            onFailure: error => error.Code switch
            {
                "Conflict.Error" => Conflict(new { error = error.Message }),
                _ => BadRequest(new { error = error.Message })
            }
        );
    }

    /// <summary>
    /// Login with email and password
    /// </summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken cancellationToken)
    {
        var command = new LoginCommand(request.Email, request.Password);
        var result = await mediator.Send(command, cancellationToken);

        return result.Match<IActionResult>(
            onSuccess: Ok,
            onFailure: error => error.Code switch
            {
                "Unauthorized.Error" => Unauthorized(new { error = error.Message }),
                _ => BadRequest(new { error = error.Message })
            }
        );
    }
}

public record RegisterUserRequest(string Email, string Password, string? DisplayName);
public record LoginRequest(string Email, string Password);
