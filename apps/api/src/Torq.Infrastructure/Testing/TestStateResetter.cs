using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Torq.Application.Common.Interfaces;
using Torq.Infrastructure.Persistence;

namespace Torq.Infrastructure.Testing;

/// <summary>
/// QA harness resetter that truncates tables, re-seeds deterministic data, flushes Redis, and clears Mailpit.
/// Registered in DI exclusively when <c>ASPNETCORE_ENVIRONMENT=Testing</c>.
/// </summary>
public sealed class TestStateResetter(
    TorqDbContext db,
    ICacheService cache,
    IHttpClientFactory httpClientFactory,
    IConfiguration configuration,
    ILogger<TestStateResetter> logger) : ITestStateResetter
{
    public async Task ResetAsync(CancellationToken cancellationToken = default)
    {
        await db.Database.ExecuteSqlRawAsync(
            """
            TRUNCATE TABLE
                order_items,
                orders,
                cart_items,
                carts,
                idempotency_records,
                outbox_messages,
                audit_events,
                refresh_tokens,
                products,
                brands,
                categories,
                users
            RESTART IDENTITY CASCADE;
            """,
            cancellationToken);

        await TorqDataSeeder.SeedAsync(db, cancellationToken);
        await cache.FlushAllAsync(cancellationToken);

        var mailpitApiUrl = configuration["Mail:ApiUrl"];
        if (!string.IsNullOrWhiteSpace(mailpitApiUrl))
        {
            try
            {
                var client = httpClientFactory.CreateClient("mailpit");
                await client.DeleteAsync($"{mailpitApiUrl.TrimEnd('/')}/api/v1/messages", cancellationToken);
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "event=mailpit_reset_skipped");
            }
        }
    }
}
