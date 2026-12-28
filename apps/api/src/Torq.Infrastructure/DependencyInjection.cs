using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using Torq.Application.Common.Interfaces;
using Torq.Infrastructure.Admin;
using Torq.Infrastructure.Auth;
using Torq.Infrastructure.Caching;
using Torq.Infrastructure.Catalog;
using Torq.Infrastructure.Commerce;
using Torq.Infrastructure.Notifications;
using Torq.Infrastructure.Persistence;
using Torq.Infrastructure.Testing;

namespace Torq.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddTorqInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration,
        bool isTestingEnvironment = false)
    {
        var postgresConnection = configuration.GetConnectionString("Postgres")
            ?? throw new InvalidOperationException("ConnectionStrings:Postgres is not configured.");

        services.AddDbContext<TorqDbContext>(options =>
            options.UseNpgsql(postgresConnection, npgsql =>
                npgsql.MigrationsAssembly(typeof(TorqDbContext).Assembly.FullName)));

        var redisConnection = configuration.GetConnectionString("Redis") ?? "localhost:6379";
        services.AddSingleton<IConnectionMultiplexer>(_ =>
        {
            var options = ConfigurationOptions.Parse(redisConnection);
            options.AbortOnConnectFail = false;
            options.ConnectTimeout = 1000;
            // Connection-level SyncTimeout (500ms) is a hard ceiling; RedisCacheService enforces a stricter
            // per-call OperationTimeout (150ms) before returning X-Cache: BYPASS.
            options.SyncTimeout = 500;
            // AllowAdmin is required solely for FLUSHDB in /api/v1/testing/reset and stays disabled outside Testing.
            options.AllowAdmin = isTestingEnvironment;
            return ConnectionMultiplexer.Connect(options);
        });

        services.AddSingleton(JwtSettings.FromConfiguration(configuration));
        services.AddSingleton<IPasswordHasher, BCryptPasswordHasher>();
        services.AddSingleton<IAuthTokenService, JwtTokenService>();
        services.AddScoped<IAuthRepository, AuthRepository>();
        services.AddScoped<ICatalogQueries, CatalogQueries>();
        services.AddScoped<ICartService, CartService>();
        services.AddScoped<IOrderService, OrderService>();
        services.AddScoped<IAdminService, AdminService>();
        services.AddSingleton<IPaymentGateway, SimulatedPaymentGateway>();
        services.AddSingleton<IInvoicePdfGenerator, QuestPdfInvoiceGenerator>();
        services.AddSingleton<IEmailSender, MailKitEmailSender>();
        services.AddHostedService<OutboxEmailWorker>();
        services.AddSingleton<IRateLimiter, RedisRateLimiter>();
        services.AddSingleton<ICacheService, RedisCacheService>();

        if (isTestingEnvironment)
        {
            services.AddScoped<ITestStateResetter, TestStateResetter>();
        }
        services.AddHttpClient("mailpit", client => client.Timeout = TimeSpan.FromSeconds(5));

        return services;
    }
}
