using Microsoft.EntityFrameworkCore;
using Prometheus;
using Serilog;
using Serilog.Formatting.Compact;
using Torq.Application;
using Torq.Application.Common.Interfaces;
using Torq.Infrastructure;
using Torq.Infrastructure.Persistence;
using Torq.WebApi.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((ctx, services, cfg) =>
{
    cfg.ReadFrom.Configuration(ctx.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
        .WriteTo.Console(new CompactJsonFormatter());
});

var isTesting = builder.Environment.IsEnvironment("Testing");
builder.Services.AddTorqApplication();
builder.Services.AddTorqInfrastructure(builder.Configuration, isTesting);

// Bind Fault Injection flags ONLY in Testing environment
builder.Services.AddSingleton(_ => new FaultInjectionOptions
{
    SkipRedisInvalidation = isTesting && builder.Configuration.GetValue<bool>("QA_FAULT_SKIP_REDIS_INVALIDATION"),
    DisableOrderOwnership = isTesting && builder.Configuration.GetValue<bool>("QA_FAULT_DISABLE_ORDER_OWNERSHIP"),
    AllowNegativeStock = isTesting && builder.Configuration.GetValue<bool>("QA_FAULT_ALLOW_NEGATIVE_STOCK"),
    BreakProductAltAndContrast = isTesting && builder.Configuration.GetValue<bool>("QA_FAULT_BREAK_PRODUCT_ALT_AND_CONTRAST"),
    PaymentGateway500 = isTesting && builder.Configuration.GetValue<bool>("QA_FAULT_PAYMENT_GATEWAY_500")
});

builder.Services.AddCors(options =>
{
    options.AddPolicy("TorqWeb", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://web:3000")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new()
    {
        Title = "TORQ Commerce API",
        Version = "v1",
        Description = "Precision Tools & Workshop Equipment Commerce Platform API"
    });
});

var app = builder.Build();

app.UseMiddleware<TraceIdMiddleware>();
app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseHttpMetrics();
app.UseCors("TorqWeb");

if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Testing"))
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapControllers();
app.MapMetrics("/metrics");

// Health probes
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

    return ready ? Results.Ok(payload) : Results.Json(payload, statusCode: StatusCodes.Status503ServiceUnavailable);
}).WithTags("Health");

// Physically register /api/v1/testing/reset ONLY when ASPNETCORE_ENVIRONMENT == "Testing"
if (app.Environment.IsEnvironment("Testing"))
{
    app.MapPost("/api/v1/testing/reset", async (ITestStateResetter resetter, CancellationToken ct) =>
    {
        await resetter.ResetAsync(ct);
        return Results.Ok(new { status = "reset_completed" });
    }).WithTags("Testing");
}

// Apply schema & seed on startup (Phase 0 baseline)
await InitializeDatabaseAsync(app.Services, app.Logger);

await app.RunAsync();

static async Task InitializeDatabaseAsync(IServiceProvider services, Microsoft.Extensions.Logging.ILogger logger)
{
    const int maxAttempts = 10;
    for (var attempt = 1; attempt <= maxAttempts; attempt++)
    {
        try
        {
            using var scope = services.CreateScope();
            var db = scope.ServiceProvider.GetRequiredService<TorqDbContext>();
            await db.Database.EnsureCreatedAsync();
            await TorqDataSeeder.SeedAsync(db);
            logger.LogInformation("event=db_initialized attempt={Attempt}", attempt);
            return;
        }
        catch (Exception ex) when (attempt < maxAttempts)
        {
            logger.LogWarning(ex, "event=db_init_retry attempt={Attempt}", attempt);
            await Task.Delay(TimeSpan.FromSeconds(2));
        }
    }
}

public partial class Program;
