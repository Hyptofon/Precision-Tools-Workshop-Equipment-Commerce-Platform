using Prometheus;
using Serilog;
using Serilog.Formatting.Compact;
using Torq.Application;
using Torq.Application.Common.Interfaces;
using Torq.Infrastructure;
using Torq.WebApi.Auth;
using Torq.WebApi.Filters;
using Torq.WebApi.Middleware;
using Torq.WebApi.Modules;

var builder = WebApplication.CreateBuilder(args);

builder.Host.UseSerilog((ctx, services, cfg) => cfg
    .ReadFrom.Configuration(ctx.Configuration)
    .ReadFrom.Services(services)
    .Enrich.FromLogContext()
    .WriteTo.Console(new CompactJsonFormatter()));

var isTesting = builder.Environment.IsEnvironment("Testing");

builder.Services.AddTorqApplication();
builder.Services.AddTorqInfrastructure(builder.Configuration, isTesting);
builder.Services.AddTorqAuth(builder.Configuration);
builder.Services.AddTorqCors();
builder.Services.AddTorqDocs();

builder.Services.AddSingleton(_ => new FaultInjectionOptions
{
    SkipRedisInvalidation = isTesting && builder.Configuration.GetValue<bool>("QA_FAULT_SKIP_REDIS_INVALIDATION"),
    DisableOrderOwnership = isTesting && builder.Configuration.GetValue<bool>("QA_FAULT_DISABLE_ORDER_OWNERSHIP"),
    AllowNegativeStock = isTesting && builder.Configuration.GetValue<bool>("QA_FAULT_ALLOW_NEGATIVE_STOCK"),
    BreakProductAltAndContrast = isTesting && builder.Configuration.GetValue<bool>("QA_FAULT_BREAK_PRODUCT_ALT_AND_CONTRAST"),
    PaymentGateway500 = isTesting && builder.Configuration.GetValue<bool>("QA_FAULT_PAYMENT_GATEWAY_500")
});

builder.Services.AddSingleton<AuthCookieService>();
builder.Services.AddScoped<LoginRateLimitFilter>();
builder.Services.AddControllers();

var app = builder.Build();

app.UseMiddleware<TraceIdMiddleware>();
app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseHttpMetrics();
app.UseCors(CorsModule.PolicyName);

app.MapTorqDocs();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapMetrics("/metrics");
app.MapTorqSystemEndpoints();

await app.InitializeTorqDatabaseAsync();
await app.RunAsync();

public partial class Program;
