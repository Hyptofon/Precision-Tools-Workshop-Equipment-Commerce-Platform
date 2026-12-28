using System.Diagnostics;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using Prometheus;
using Serilog;
using Serilog.Formatting.Compact;
using Torq.Application;
using Torq.Application.Common.Interfaces;
using Torq.Domain.Constants;
using Torq.Infrastructure;
using Torq.Infrastructure.Auth;
using Torq.Infrastructure.Persistence;
using Torq.WebApi.Auth;
using Torq.WebApi.Filters;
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
var jwtSettings = JwtSettings.FromConfiguration(builder.Configuration);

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

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtSettings.Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SigningKey)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(15),
            RoleClaimType = "role",
            NameClaimType = "sub"
        };
        options.Events = new JwtBearerEvents
        {
            OnChallenge = async context =>
            {
                context.HandleResponse();
                await WriteAuthProblemAsync(
                    context.HttpContext,
                    StatusCodes.Status401Unauthorized,
                    "Unauthorized",
                    "Authentication is required.",
                    TorqErrorCodes.Unauthorized);
            },
            OnForbidden = async context =>
            {
                await WriteAuthProblemAsync(
                    context.HttpContext,
                    StatusCodes.Status403Forbidden,
                    "Forbidden",
                    "You do not have permission to access this resource.",
                    TorqErrorCodes.Forbidden);
            }
        };
    });

builder.Services.AddAuthorizationBuilder()
    .AddPolicy("AdminOnly", policy => policy.RequireRole("admin"));

builder.Services.AddCors(options =>
{
    options.AddPolicy("TorqWeb", policy =>
    {
        policy.WithOrigins("http://localhost:3000", "http://localhost:13000", "http://web:3000")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});

builder.Services.AddSingleton<AuthCookieService>();
builder.Services.AddScoped<LoginRateLimitFilter>();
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
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Paste your JWT access token here."
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
            },
            Array.Empty<string>()
        }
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

app.UseAuthentication();
app.UseAuthorization();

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

await InitializeDatabaseAsync(app.Services, app.Logger);

await app.RunAsync();

static async Task WriteAuthProblemAsync(
    HttpContext context,
    int statusCode,
    string title,
    string detail,
    string errorCode)
{
    if (context.Response.HasStarted)
    {
        return;
    }

    context.Response.StatusCode = statusCode;
    context.Response.ContentType = "application/problem+json; charset=utf-8";

    var problem = new ProblemDetails
    {
        Type = $"https://torq.dev/errors/{errorCode.ToLowerInvariant().Replace('_', '-')}",
        Title = title,
        Status = statusCode,
        Detail = detail
    };
    problem.Extensions["errorCode"] = errorCode;
    problem.Extensions["traceId"] = Activity.Current?.Id ?? context.TraceIdentifier;

    await context.Response.WriteAsJsonAsync(problem, problem.GetType(), options: null,
        contentType: "application/problem+json; charset=utf-8");
}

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
