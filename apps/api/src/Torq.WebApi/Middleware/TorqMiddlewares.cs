using System.Diagnostics;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Torq.Application.Common.Exceptions;
using Torq.Application.Common.Exceptions.Auth;
using Torq.Application.Common.Exceptions.External;
using Torq.Application.Common.Exceptions.Resources;
using Torq.Domain.Constants;
using Torq.Domain.Exceptions;

namespace Torq.WebApi.Middleware;

/// <summary>Propagates the correlation trace identifier via the <c>X-Trace-Id</c> response header.</summary>
public sealed class TraceIdMiddleware(RequestDelegate next)
{
    public const string HeaderName = "X-Trace-Id";

    public async Task InvokeAsync(HttpContext context)
    {
        var traceId = Activity.Current?.Id ?? context.TraceIdentifier;
        context.Response.OnStarting(() =>
        {
            context.Response.Headers[HeaderName] = traceId;
            return Task.CompletedTask;
        });

        await next(context);
    }
}

/// <summary>Applies baseline HTTP security headers (CSP, X-Content-Type-Options, X-Frame-Options, Referrer/Permissions).</summary>
public sealed class SecurityHeadersMiddleware(RequestDelegate next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        context.Response.OnStarting(() =>
        {
            var headers = context.Response.Headers;
            headers["X-Content-Type-Options"] = "nosniff";
            headers["X-Frame-Options"] = "DENY";
            headers["Referrer-Policy"] = "strict-origin-when-cross-origin";
            headers["Permissions-Policy"] = "camera=(), microphone=(), geolocation=()";
            headers["Content-Security-Policy"] =
                "default-src 'self'; img-src 'self' data: https:; script-src 'self' 'unsafe-inline'; style-src 'self' 'unsafe-inline'; frame-ancestors 'none'";
            return Task.CompletedTask;
        });

        await next(context);
    }
}

/// <summary>Maps validation, domain, application, and unhandled exceptions into RFC 7807 Problem Details without leaking stack traces.</summary>
public sealed class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (ValidationException ex)
        {
            var errors = ex.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

            await WriteProblemAsync(
                context,
                StatusCodes.Status400BadRequest,
                "Validation failed",
                "One or more validation errors occurred.",
                TorqErrorCodes.ValidationError,
                new Dictionary<string, object?> { ["errors"] = errors });
        }
        catch (TorqDomainException ex)
        {
            var statusCode = ex switch
            {
                InsufficientStockException => StatusCodes.Status409Conflict,
                _ => StatusCodes.Status400BadRequest
            };
            await WriteProblemAsync(context, statusCode, ex.ErrorCode, ex.Message, ex.ErrorCode);
        }
        catch (TorqApplicationException ex)
        {
            var statusCode = ex switch
            {
                UnauthorizedException => StatusCodes.Status401Unauthorized,
                ForbiddenAccessException => StatusCodes.Status403Forbidden,
                ResourceNotFoundException => StatusCodes.Status404NotFound,
                ConflictException => StatusCodes.Status409Conflict,
                UnprocessableEntityException => StatusCodes.Status422UnprocessableEntity,
                PaymentGatewayException => StatusCodes.Status502BadGateway,
                _ => StatusCodes.Status400BadRequest
            };
            await WriteProblemAsync(context, statusCode, ex.ErrorCode, ex.Message, ex.ErrorCode);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "event=unhandled_exception traceId={TraceId} path={Path}",
                Activity.Current?.Id ?? context.TraceIdentifier,
                context.Request.Path);

            await WriteProblemAsync(
                context,
                StatusCodes.Status500InternalServerError,
                "Internal server error",
                "An unexpected error occurred.",
                TorqErrorCodes.InternalError);
        }
    }

    private static async Task WriteProblemAsync(
        HttpContext context,
        int statusCode,
        string title,
        string detail,
        string errorCode,
        IDictionary<string, object?>? extensions = null)
    {
        if (context.Response.HasStarted)
        {
            return;
        }

        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/problem+json; charset=utf-8";

        var traceId = Activity.Current?.Id ?? context.TraceIdentifier;
        var problem = new ProblemDetails
        {
            Type = $"https://torq.dev/errors/{errorCode.ToLowerInvariant().Replace('_', '-')}",
            Title = title,
            Status = statusCode,
            Detail = detail
        };
        problem.Extensions["errorCode"] = errorCode;
        problem.Extensions["traceId"] = traceId;

        if (extensions is not null)
        {
            foreach (var (key, value) in extensions)
            {
                problem.Extensions[key] = value;
            }
        }

        await context.Response.WriteAsJsonAsync(problem, problem.GetType(), options: null,
            contentType: "application/problem+json; charset=utf-8");
    }
}
