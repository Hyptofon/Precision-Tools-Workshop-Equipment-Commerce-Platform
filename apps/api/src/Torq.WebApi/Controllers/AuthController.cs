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

[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController(IMediator mediator, AuthCookieService cookies) : ControllerBase
{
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
