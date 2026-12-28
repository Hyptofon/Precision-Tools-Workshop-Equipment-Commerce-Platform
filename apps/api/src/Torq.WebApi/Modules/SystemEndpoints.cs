using Torq.Application.Common.Interfaces;
using Torq.Infrastructure.Persistence;

namespace Torq.WebApi.Modules;

public static class SystemEndpoints
{
    public static WebApplication MapTorqSystemEndpoints(this WebApplication app)
    {
        app.MapGet("/health/live", () => Results.Ok(new { status = "live" }))
            .WithTags("Health");

        app.MapGet("/health/ready", async (TorqDbContext db, ICacheService cache, CancellationToken ct) =>
        {
            bool dbOk;
            try
            {
                dbOk = await db.Database.CanConnectAsync(ct);
            }
            catch
            {
                dbOk = false;
            }

            var redisOk = await cache.PingAsync(ct);
            var ready = dbOk && redisOk;
            var payload = new
            {
                status = ready ? "ready" : "degraded",
                checks = new
                {
                    postgresql = dbOk ? "healthy" : "unhealthy",
                    redis = redisOk ? "healthy" : "unhealthy"
                }
            };

            return ready
                ? Results.Ok(payload)
                : Results.Json(payload, statusCode: StatusCodes.Status503ServiceUnavailable);
        }).WithTags("Health");

        // Physically register /api/v1/testing/reset ONLY when ASPNETCORE_ENVIRONMENT == "Testing".
        if (app.Environment.IsEnvironment("Testing"))
        {
            app.MapPost("/api/v1/testing/reset", async (ITestStateResetter resetter, CancellationToken ct) =>
            {
                await resetter.ResetAsync(ct);
                return Results.Ok(new { status = "reset_completed" });
            }).WithTags("Testing");
        }

        return app;
    }
}
