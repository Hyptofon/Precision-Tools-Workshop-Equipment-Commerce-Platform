using System.Diagnostics;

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
