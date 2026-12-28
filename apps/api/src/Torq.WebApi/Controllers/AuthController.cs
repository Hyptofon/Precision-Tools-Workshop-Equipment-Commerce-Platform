using System.Diagnostics;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Torq.Application.Common.Interfaces;
using Torq.Application.Features.Auth;
using Torq.Application.Features.Auth.Login;
using Torq.Application.Features.Auth.Logout;
using Torq.Application.Features.Auth.Me;
using Torq.Application.Features.Auth.Refresh;
using Torq.Application.Features.Auth.Register;
using Torq.Domain.Constants;
using Torq.Domain.Exceptions;
using Torq.WebApi.Contracts;

namespace Torq.WebApi.Controllers;

[ApiController]
[Route("api/v1/auth")]
public sealed class AuthController(
    IMediator mediator,
    IRateLimiter rateLimiter,
    IHostEnvironment environment) : ControllerBase
{
    public const string RefreshCookieName = "torq_refresh_token";
    private const int LoginMaxRequests = 5;
    private static readonly TimeSpan LoginWindow = TimeSpan.FromSeconds(60);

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

        SetRefreshCookie(result.RefreshToken, result.RefreshTokenExpiresAt);
        return StatusCode(StatusCodes.Status201Created, MapAuthResponse(result));
    }

    [HttpPost("login")]
    [ProducesResponseType<AuthResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status429TooManyRequests)]
    public async Task<ActionResult<AuthResponse>> Login(
        [FromBody] LoginRequest request,
        CancellationToken cancellationToken)
    {
        var identity = ResolveLoginRateLimitIdentity(request.Email);
        var limit = await rateLimiter.CheckAsync("auth-login", identity, LoginMaxRequests, LoginWindow, cancellationToken);
        if (!limit.Allowed)
        {
            Response.Headers["Retry-After"] = limit.RetryAfterSeconds.ToString();
            var traceId = Activity.Current?.Id ?? HttpContext.TraceIdentifier;
            var problem = new ProblemDetails
            {
                Type = "https://torq.dev/errors/rate-limit-exceeded",
                Title = "Too many requests",
                Status = StatusCodes.Status429TooManyRequests,
                Detail = $"Too many login attempts. Retry after {limit.RetryAfterSeconds} seconds."
            };
            problem.Extensions["errorCode"] = TorqErrorCodes.RateLimitExceeded;
            problem.Extensions["traceId"] = traceId;
            return new ObjectResult(problem)
            {
                StatusCode = StatusCodes.Status429TooManyRequests,
                ContentTypes = { "application/problem+json; charset=utf-8" }
            };
        }

        var result = await mediator.Send(new LoginCommand(request.Email, request.Password), cancellationToken);
        SetRefreshCookie(result.RefreshToken, result.RefreshTokenExpiresAt);
        return Ok(MapAuthResponse(result));
    }

    [HttpPost("refresh")]
    [ProducesResponseType<AuthResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<AuthResponse>> Refresh(
        [FromBody] RefreshRequest? request,
        CancellationToken cancellationToken)
    {
        var rawToken = Request.Cookies.TryGetValue(RefreshCookieName, out var cookieToken) && !string.IsNullOrWhiteSpace(cookieToken)
            ? cookieToken
            : request?.RefreshToken;

        var result = await mediator.Send(new RefreshTokenCommand(rawToken), cancellationToken);
        SetRefreshCookie(result.RefreshToken, result.RefreshTokenExpiresAt);
        return Ok(MapAuthResponse(result));
    }

    [HttpPost("logout")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Logout(
        [FromBody] RefreshRequest? request,
        CancellationToken cancellationToken)
    {
        var rawToken = Request.Cookies.TryGetValue(RefreshCookieName, out var cookieToken) && !string.IsNullOrWhiteSpace(cookieToken)
            ? cookieToken
            : request?.RefreshToken;

        await mediator.Send(new LogoutCommand(rawToken), cancellationToken);
        Response.Cookies.Delete(RefreshCookieName, BuildCookieOptions(DateTimeOffset.UtcNow.AddDays(-1)));
        return NoContent();
    }

    [Authorize]
    [HttpGet("me")]
    [ProducesResponseType<UserResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<UserResponse>> Me(CancellationToken cancellationToken)
    {
        var sub = User.FindFirstValue(JwtRegisteredClaimNames.Sub) ?? User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(sub, out var userId))
        {
            throw new UnauthorizedAccessDomainException("Invalid access token.");
        }

        var profile = await mediator.Send(new GetCurrentUserQuery(userId), cancellationToken);
        return Ok(MapUserResponse(profile));
    }

    private string ResolveLoginRateLimitIdentity(string? email)
    {
        var normalizedEmail = (email ?? "unknown").Trim().ToLowerInvariant();
        if (environment.IsEnvironment("Testing") &&
            Request.Headers.TryGetValue("X-Test-Client-Ip", out var testClientIp) &&
            !string.IsNullOrWhiteSpace(testClientIp))
        {
            return $"{testClientIp.ToString().Trim()}:{normalizedEmail}";
        }

        var remoteIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return $"{remoteIp}:{normalizedEmail}";
    }

    private void SetRefreshCookie(string rawRefreshToken, DateTimeOffset expiresAt) =>
        Response.Cookies.Append(RefreshCookieName, rawRefreshToken, BuildCookieOptions(expiresAt));

    private CookieOptions BuildCookieOptions(DateTimeOffset expiresAt) => new()
    {
        HttpOnly = true,
        Secure = !environment.IsDevelopment() && !environment.IsEnvironment("Testing"),
        SameSite = SameSiteMode.Lax,
        Expires = expiresAt,
        Path = "/api/v1/auth"
    };

    private static AuthResponse MapAuthResponse(AuthResultDto dto) =>
        new(dto.AccessToken, dto.AccessTokenExpiresAt, MapUserResponse(dto.User));

    private static UserResponse MapUserResponse(UserProfileDto dto) =>
        new(dto.Id, dto.Email, dto.FullName, dto.Role, dto.CreatedAt);
}
