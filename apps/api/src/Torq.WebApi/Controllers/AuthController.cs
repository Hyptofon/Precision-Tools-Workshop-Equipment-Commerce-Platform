using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Torq.Application.Features.Auth.Login;
using Torq.Application.Features.Auth.Logout;
using Torq.Application.Features.Auth.Me;
using Torq.Application.Features.Auth.Refresh;
using Torq.Application.Features.Auth.Register;
using Torq.WebApi.Auth;
using Torq.WebApi.Contracts;
using Torq.WebApi.Filters;

namespace Torq.WebApi.Controllers;

/// <summary>
/// Authentication and session management endpoints (JWT access tokens and rotating refresh cookies).
/// </summary>
[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController(IMediator mediator, AuthCookieService cookies) : ControllerBase
{
    /// <summary>Registers a new customer account and issues a JWT access token plus refresh cookie.</summary>
    /// <remarks>Client-supplied roles are ignored; self-registered users always receive the <c>customer</c> role.</remarks>
    /// <response code="201">Account created and session established.</response>
    /// <response code="400">Validation failed (email domain, password policy, or full name).</response>
    /// <response code="409">An account with this email already exists.</response>
    [HttpPost("register")]
    [ProducesResponseType<AuthResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<AuthResponse>> Register(
        [FromBody] RegisterRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(
            new RegisterCommand(request.Email, request.Password, request.FullName),
            cancellationToken);

        cookies.SetRefreshCookie(Response, result.RefreshToken, result.RefreshTokenExpiresAt);
        return StatusCode(StatusCodes.Status201Created, result.ToResponse());
    }

    /// <summary>Authenticates a user by email and password.</summary>
    /// <remarks>Rate limited to 5 requests per 60 seconds per IP and email.</remarks>
    /// <response code="200">Authentication succeeded.</response>
    /// <response code="401">Invalid email or password.</response>
    /// <response code="429">Login rate limit exceeded; inspect <c>Retry-After</c>.</response>
    [HttpPost("login")]
    [ServiceFilter<LoginRateLimitFilter>]
    [ProducesResponseType<AuthResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<AuthResponse>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var result = await mediator.Send(new LoginCommand(request.Email, request.Password), cancellationToken);
        cookies.SetRefreshCookie(Response, result.RefreshToken, result.RefreshTokenExpiresAt);
        return Ok(result.ToResponse());
    }

    /// <summary>Rotates the active refresh token and returns a fresh JWT access token.</summary>
    /// <remarks>Reusing an already revoked refresh token revokes the entire token family immediately.</remarks>
    /// <response code="200">Token rotated successfully.</response>
    /// <response code="401">Refresh token missing, invalid, expired, or reused.</response>
    [HttpPost("refresh")]
    [ProducesResponseType<AuthResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponse>> Refresh(
        [FromBody] RefreshRequest? request,
        CancellationToken cancellationToken)
    {
        var rawToken = cookies.GetRefreshToken(Request, request?.RefreshToken);
        var result = await mediator.Send(new RefreshTokenCommand(rawToken), cancellationToken);
        cookies.SetRefreshCookie(Response, result.RefreshToken, result.RefreshTokenExpiresAt);
        return Ok(result.ToResponse());
    }

    /// <summary>Revokes the current refresh token and clears the auth cookie.</summary>
    /// <response code="204">Session terminated.</response>
    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Logout(
        [FromBody] RefreshRequest? request,
        CancellationToken cancellationToken)
    {
        var rawToken = cookies.GetRefreshToken(Request, request?.RefreshToken);
        await mediator.Send(new LogoutCommand(rawToken), cancellationToken);
        cookies.DeleteRefreshCookie(Response);
        return NoContent();
    }

    /// <summary>Returns the profile of the currently authenticated user.</summary>
    /// <response code="200">Authenticated user profile.</response>
    /// <response code="401">Missing, invalid, or expired JWT access token.</response>
    [Authorize]
    [HttpGet("me")]
    [ProducesResponseType<UserResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UserResponse>> Me(CancellationToken cancellationToken)
    {
        var profile = await mediator.Send(new GetCurrentUserQuery(User.GetRequiredUserId()), cancellationToken);
        return Ok(profile.ToResponse());
    }
}
