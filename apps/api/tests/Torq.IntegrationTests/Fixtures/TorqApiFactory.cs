using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using StackExchange.Redis;
using Testcontainers.PostgreSql;
using Testcontainers.Redis;
using Xunit;

namespace Torq.IntegrationTests.Fixtures;

/// <summary>
/// Hosts <c>Torq.WebApi</c> in the <c>Testing</c> environment backed by real Testcontainers PostgreSQL 16 and Redis 7.
/// </summary>
public sealed class TorqApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly PostgreSqlContainer _postgres = new PostgreSqlBuilder()
        .WithImage("postgres:16-alpine")
        .WithDatabase("torq_integration")
        .WithUsername("torq")
        .WithPassword("torq_test_password")
        .Build();

    private readonly RedisContainer _redis = new RedisBuilder()
        .WithImage("redis:7-alpine")
        .Build();

    public string PostgresConnectionString => _postgres.GetConnectionString();
    public string RedisConnectionString => _redis.GetConnectionString();

    public async Task InitializeAsync()
    {
        await Task.WhenAll(_postgres.StartAsync(), _redis.StartAsync());
        // Force host creation and DB seeding before tests execute.
        _ = CreateClient();
    }

    public new async Task DisposeAsync()
    {
        await base.DisposeAsync();
        await Task.WhenAll(_postgres.DisposeAsync().AsTask(), _redis.DisposeAsync().AsTask());
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        // UseSetting applies before top-level Program.cs reads builder.Configuration in minimal hosting.
        builder.UseSetting("ConnectionStrings:Postgres", _postgres.GetConnectionString());
        builder.UseSetting("ConnectionStrings:Redis", _redis.GetConnectionString());
        builder.UseSetting("Jwt:Issuer", "torq-api-tests");
        builder.UseSetting("Jwt:Audience", "torq-web-tests");
        builder.UseSetting("Jwt:SigningKey", "torq-integration-test-signing-key-at-least-32-bytes!");
        builder.UseSetting("Jwt:AccessTokenMinutes", "15");
        builder.UseSetting("Smtp:Host", "127.0.0.1");
        builder.UseSetting("Smtp:Port", "1025");
    }

    public async Task<IConnectionMultiplexer> ConnectRedisAsync() =>
        await ConnectionMultiplexer.ConnectAsync(_redis.GetConnectionString());
}
