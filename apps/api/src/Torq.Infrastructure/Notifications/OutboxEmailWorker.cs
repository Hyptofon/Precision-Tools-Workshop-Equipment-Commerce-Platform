using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Torq.Application.Common.Interfaces;
using Torq.Domain.Enums;
using Torq.Infrastructure.Persistence;

namespace Torq.Infrastructure.Notifications;

/// <summary>
/// Background worker polling pending <c>outbox_messages</c> and sending confirmation emails via <see cref="IEmailSender"/>.
/// Keeps checkout decoupled from SMTP availability with retry backoff up to 5 attempts.
/// </summary>
public sealed class OutboxEmailWorker(
    IServiceScopeFactory scopeFactory,
    ILogger<OutboxEmailWorker> logger) : BackgroundService
{
    private static readonly TimeSpan PollInterval = TimeSpan.FromSeconds(2);

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await ProcessBatchAsync(stoppingToken);
            }
            catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogWarning(ex, "event=outbox_worker_poll_error");
            }

            await Task.Delay(PollInterval, stoppingToken);
        }
    }

    private async Task ProcessBatchAsync(CancellationToken cancellationToken)
    {
        using var scope = scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<TorqDbContext>();
        var emailSender = scope.ServiceProvider.GetRequiredService<IEmailSender>();

        var pending = await db.OutboxMessages
            .Where(m => m.Status == OutboxMessageStatus.Pending && m.AttemptCount < 5)
            .OrderBy(m => m.CreatedAt)
            .Take(10)
            .ToListAsync(cancellationToken);

        foreach (var message in pending)
        {
            try
            {
                if (message.EventType == "OrderConfirmed")
                {
                    using var doc = JsonDocument.Parse(message.PayloadJson);
                    var root = doc.RootElement;
                    var orderNumber = root.GetProperty("orderNumber").GetString() ?? "ORDER";
                    var email = root.GetProperty("customerEmail").GetString() ?? "";
                    var total = root.GetProperty("totalAmount").GetDecimal();
                    var currency = root.GetProperty("currency").GetString() ?? "UAH";

                    var subject = $"TORQ Order Confirmed — {orderNumber}";
                    var text = $"Thank you for your order {orderNumber}. Total amount: {total:F2} {currency}.";
                    var html = $"<h2>Thank you for your order {orderNumber}</h2><p>Total amount: <strong>{total:F2} {currency}</strong></p>";

                    await emailSender.SendAsync(email, subject, html, text, cancellationToken);
                }
                else if (message.EventType == "OrderStatusUpdated")
                {
                    using var doc = JsonDocument.Parse(message.PayloadJson);
                    var root = doc.RootElement;
                    var orderNumber = root.GetProperty("orderNumber").GetString() ?? "ORDER";
                    var email = root.GetProperty("customerEmail").GetString() ?? "";
                    var status = root.GetProperty("status").GetString() ?? "updated";

                    var subject = $"TORQ Order {orderNumber} — Status: {status}";
                    var text = $"Your order {orderNumber} status has been updated to: {status}.";
                    var html = $"<h2>Order {orderNumber} updated</h2><p>New status: <strong>{status}</strong></p>";

                    await emailSender.SendAsync(email, subject, html, text, cancellationToken);
                }

                message.MarkProcessed();
            }
            catch (Exception ex)
            {
                message.RecordFailure(ex.Message);
                logger.LogWarning(ex, "event=outbox_delivery_failed messageId={MessageId} attempt={Attempt}",
                    message.Id, message.AttemptCount);
            }
        }

        if (pending.Count > 0)
        {
            await db.SaveChangesAsync(cancellationToken);
        }
    }
}
