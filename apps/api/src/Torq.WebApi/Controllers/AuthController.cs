using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Torq.Application.Common.Exceptions.Resources;
using Torq.Application.Common.Exceptions.Auth;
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
    /// <param name="request">Registration payload. Any client-supplied role is ignored.</param>
    /// <param name="cancellationToken">Cancelled if the HTTP request is aborted by the client.</param>
    /// <returns>The created user's profile together with a fresh access token.</returns>
    /// <remarks>Self-registered users always receive the <c>customer</c> role. Refresh cookie is managed by <see cref="AuthCookieService"/>.</remarks>
    /// <exception cref="FluentValidation.ValidationException">Email, password, or full name fails validation.</exception>
    /// <exception cref="ConflictException">An account with this email already exists.</exception>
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
    /// <param name="request">User credentials.</param>
    /// <param name="cancellationToken">Cancelled if the HTTP request is aborted by the client.</param>
    /// <returns>The authenticated user's profile together with a fresh access token.</returns>
    /// <remarks>Rate limited by <see cref="LoginRateLimitFilter"/>; inspect <c>Retry-After</c> on <c>429</c>.</remarks>
    /// <exception cref="UnauthorizedException">Credentials are invalid or the account is inactive.</exception>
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
    /// <param name="request">Optional body containing the refresh token when the HttpOnly cookie is absent.</param>
    /// <param name="cancellationToken">Cancelled if the HTTP request is aborted by the client.</param>
    /// <returns>The user profile with a newly issued access token (and rotated cookie).</returns>
    /// <remarks>
    /// Token is resolved from the <see cref="AuthCookieService.RefreshCookieName"/> cookie first, then from <paramref name="request"/>.
    /// Presenting a previously revoked token triggers reuse detection in <see cref="RefreshTokenCommandHandler"/>,
    /// revokes the entire token family, and returns <c>errorCode: REFRESH_TOKEN_REUSED</c>.
    /// </remarks>
    /// <exception cref="UnauthorizedException">Refresh token is missing, invalid, expired, or reused.</exception>
    /// <response code="200">Token rotated successfully.</response>
    /// <response code="401">Refresh token missing, invalid, expired (<c>UNAUTHORIZED</c>), or compromised (<c>REFRESH_TOKEN_REUSED</c>).</response>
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
    /// <param name="request">Optional body containing the refresh token when the HttpOnly cookie is absent.</param>
    /// <param name="cancellationToken">Cancelled if the HTTP request is aborted by the client.</param>
    /// <returns>Empty <c>204 No Content</c> response.</returns>
    /// <remarks>Idempotent: missing or already-revoked tokens still clear the cookie and return <c>204</c>.</remarks>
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
    /// <param name="cancellationToken">Cancelled if the HTTP request is aborted by the client.</param>
    /// <returns>The authenticated user's profile.</returns>
    /// <remarks>Requires a valid <c>Authorization: Bearer &lt;token&gt;</c> header.</remarks>
    /// <exception cref="UnauthorizedException">JWT is missing, malformed, or references an unknown user.</exception>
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
