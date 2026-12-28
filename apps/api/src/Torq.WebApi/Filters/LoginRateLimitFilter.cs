using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Torq.Application.Common.Interfaces;
using Torq.Domain.Constants;
using Torq.WebApi.Contracts;

namespace Torq.WebApi.Filters;

/// <summary>
/// Action filter enforcing <see cref="MaxRequests"/> login attempts per <see cref="Window"/>.
/// Honors <c>X-Test-Client-Ip</c> strictly in <c>Testing</c> so parallel 429 tests never collide.
/// </summary>
public sealed class LoginRateLimitFilter(
    IRateLimiter rateLimiter,
    IHostEnvironment environment) : IAsyncActionFilter
{
    private const int MaxRequests = 5;
    private static readonly TimeSpan Window = TimeSpan.FromSeconds(60);

    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var email = context.ActionArguments.Values
            .OfType<LoginRequest>()
            .FirstOrDefault()?.Email;

        var identity = ResolveIdentity(context.HttpContext, email);
        var result = await rateLimiter.CheckAsync(
            "auth-login",
            identity,
            MaxRequests,
            Window,
            context.HttpContext.RequestAborted);

        if (!result.Allowed)
        {
            context.HttpContext.Response.Headers["Retry-After"] = result.RetryAfterSeconds.ToString();
            var problem = new ProblemDetails
            {
                Type = "https://torq.dev/errors/rate-limit-exceeded",
                Title = "Too many requests",
                Status = StatusCodes.Status429TooManyRequests,
                Detail = $"Too many login attempts. Retry after {result.RetryAfterSeconds} seconds."
            };
            problem.Extensions["errorCode"] = TorqErrorCodes.RateLimitExceeded;
            problem.Extensions["traceId"] = Activity.Current?.Id ?? context.HttpContext.TraceIdentifier;

            context.Result = new ObjectResult(problem)
            {
                StatusCode = StatusCodes.Status429TooManyRequests,
                ContentTypes = { "application/problem+json; charset=utf-8" }
            };
            return;
        }

        await next();
    }

    private string ResolveIdentity(HttpContext httpContext, string? email)
    {
        var normalizedEmail = (email ?? "unknown").Trim().ToLowerInvariant();
        if (environment.IsEnvironment("Testing") &&
            httpContext.Request.Headers.TryGetValue("X-Test-Client-Ip", out var testClientIp) &&
            !string.IsNullOrWhiteSpace(testClientIp))
        {
            return $"{testClientIp.ToString().Trim()}:{normalizedEmail}";
        }

        var remoteIp = httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        return $"{remoteIp}:{normalizedEmail}";
    }
}
