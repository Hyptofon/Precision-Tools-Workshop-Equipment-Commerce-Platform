using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Torq.Application.Common.Exceptions.Auth;
using Torq.Application.Common.Exceptions.Resources;
using Torq.Application.Common.Interfaces;
using Torq.Application.Features.Orders.Dtos;
using Torq.Domain.Constants;
using Torq.Domain.Entities;
using Torq.Domain.Exceptions;
using Torq.Domain.Services;
using Torq.Infrastructure.Persistence;

namespace Torq.Infrastructure.Commerce;

/// <summary>
/// Handles transactional idempotent checkout (conditional atomic stock deduction + payment adapter +
/// outbox message + post-commit Redis invalidation), order queries, and ownership-guarded PDF invoicing.
/// </summary>
public sealed class OrderService(
    TorqDbContext db,
    ICacheService cache,
    IPaymentGateway paymentGateway,
    IInvoicePdfGenerator invoicePdfGenerator,
    FaultInjectionOptions faultOptions,
    ILogger<OrderService> logger) : IOrderService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<CheckoutExecutionResult> CheckoutAsync(
        Guid userId,
        string idempotencyKey,
        ShippingAddressDto shippingAddress,
        string paymentMethod,
        CancellationToken cancellationToken = default)
    {
        var requestHash = ComputeRequestHash(shippingAddress, paymentMethod);

        // 1. Check for existing idempotency record before starting a write transaction.
        var existingRecord = await db.IdempotencyRecords
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Key == idempotencyKey && r.UserId == userId, cancellationToken);

        if (existingRecord is not null)
        {
            if (!string.Equals(existingRecord.RequestHash, requestHash, StringComparison.Ordinal))
            {
                throw UnprocessableEntityException.IdempotencyPayloadMismatch();
            }

            var replayed = JsonSerializer.Deserialize<OrderDetailDto>(existingRecord.ResponseBodyJson, JsonOptions)!;
            return new CheckoutExecutionResult(replayed, true, existingRecord.ResponseStatusCode);
        }

        var user = await db.Users.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == userId, cancellationToken)
            ?? throw UnauthorizedException.UserNotFound();

        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        var cart = await db.Carts
            .Include(c => c.Items)
            .ThenInclude(i => i.Product)
            .FirstOrDefaultAsync(c => c.UserId == userId, cancellationToken);

        if (cart is null || cart.Items.Count == 0)
        {
            throw new DomainRuleException("Cart is empty. Add items before checking out.");
        }

        // 2. Atomically deduct stock per item inside PostgreSQL transaction to guarantee zero overselling.
        var touchedSlugs = new List<string>(cart.Items.Count);
        foreach (var item in cart.Items.OrderBy(i => i.ProductId))
        {
            touchedSlugs.Add(item.Product.Slug);

            if (faultOptions.AllowNegativeStock)
            {
                // Fault injection mode for proving L2 concurrency overselling tests catch missing guards.
                await db.Database.ExecuteSqlInterpolatedAsync(
                    $"""
                    UPDATE products
                    SET stock_quantity = stock_quantity - {item.Quantity},
                        version = version + 1
                    WHERE id = {item.ProductId} AND is_active = true
                    """,
                    cancellationToken);
                continue;
            }

            var affected = await db.Database.ExecuteSqlInterpolatedAsync(
                $"""
                UPDATE products
                SET stock_quantity = stock_quantity - {item.Quantity},
                    version = version + 1
                WHERE id = {item.ProductId}
                  AND stock_quantity >= {item.Quantity}
                  AND is_active = true
                """,
                cancellationToken);

            if (affected == 0)
            {
                await transaction.RollbackAsync(cancellationToken);
                throw new InsufficientStockException(
                    $"Insufficient stock for SKU '{item.Product.Sku}'.");
            }
        }

        // 3. Authoritative server-side pricing calculation.
        var pricing = OrderPricingCalculator.Calculate(
            cart.Items.Select(i => (i.Product.Price, i.Quantity)));

        var orderNumber = $"TORQ-{DateTime.UtcNow.Year}-{Random.Shared.Next(100000, 999999)}";

        // 4. Charge external payment adapter; exceptions roll back the transaction leaving stock & cart untouched.
        string paymentRef;
        try
        {
            paymentRef = await paymentGateway.ChargeAsync(
                orderNumber,
                pricing.TotalAmount,
                OrderPricingCalculator.DefaultCurrency,
                paymentMethod,
                cancellationToken);
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            throw;
        }

        // 5. Persist order, immutable line-item snapshots, outbox event, idempotency record, and clear cart.
        var orderId = Guid.CreateVersion7();
        var orderItems = cart.Items
            .Select(i => OrderItem.CreateSnapshot(orderId, i.Product, i.Quantity))
            .ToList();

        var addressJson = JsonSerializer.Serialize(shippingAddress, JsonOptions);
        var order = Order.Create(orderNumber, userId, pricing, addressJson, paymentRef, orderItems);
        // Align Order.Id with OrderItem.OrderId snapshots.
        typeof(Order).GetProperty(nameof(Order.Id))!.SetValue(order, orderId);

        var detailDto = MapDetail(order, shippingAddress);
        var responseJson = JsonSerializer.Serialize(detailDto, JsonOptions);

        var outboxPayload = JsonSerializer.Serialize(new
        {
            orderId = order.Id,
            orderNumber = order.OrderNumber,
            customerEmail = user.Email,
            totalAmount = order.TotalAmount,
            currency = order.Currency,
            items = order.Items.Select(i => new { i.ProductSku, i.ProductName, i.Quantity, i.LineTotal })
        }, JsonOptions);

        await db.Orders.AddAsync(order, cancellationToken);
        await db.OutboxMessages.AddAsync(OutboxMessage.Create("OrderConfirmed", outboxPayload), cancellationToken);
        await db.IdempotencyRecords.AddAsync(
            IdempotencyRecord.Create(idempotencyKey, userId, requestHash, 201, responseJson),
            cancellationToken);
        db.CartItems.RemoveRange(cart.Items);
        cart.Touch();

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        // 6. Post-commit Redis invalidation (skipped only when QA_FAULT_SKIP_REDIS_INVALIDATION=true in Testing).
        if (!faultOptions.SkipRedisInvalidation)
        {
            await cache.IncrementCatalogVersionAsync(cancellationToken);
            foreach (var slug in touchedSlugs.Distinct(StringComparer.OrdinalIgnoreCase))
            {
                await cache.RemoveAsync(TorqCacheKeys.ProductBySlug(slug), cancellationToken);
            }
        }
        else
        {
            logger.LogWarning("event=fault_injection_skip_redis_invalidation orderNumber={OrderNumber}", order.OrderNumber);
        }

        return new CheckoutExecutionResult(detailDto, false, 201);
    }

    public async Task<IReadOnlyList<OrderSummaryDto>> ListUserOrdersAsync(
        Guid userId,
        CancellationToken cancellationToken = default) =>
        await db.Orders
            .AsNoTracking()
            .Where(o => o.UserId == userId)
            .OrderByDescending(o => o.CreatedAt)
            .Select(o => new OrderSummaryDto(
                o.Id,
                o.OrderNumber,
                o.Status.ToString().ToLowerInvariant(),
                o.TotalAmount,
                o.Currency,
                o.Items.Count,
                o.CreatedAt))
            .ToListAsync(cancellationToken);

    public async Task<OrderDetailDto> GetOrderByIdAsync(
        Guid userId,
        bool isAdmin,
        Guid orderId,
        CancellationToken cancellationToken = default)
    {
        var order = await LoadOrderWithOwnershipCheckAsync(userId, isAdmin, orderId, cancellationToken);
        var address = JsonSerializer.Deserialize<ShippingAddressDto>(order.ShippingAddressJson, JsonOptions)!;
        return MapDetail(order, address);
    }

    public async Task<(byte[] Content, string FileName)> GenerateInvoicePdfAsync(
        Guid userId,
        bool isAdmin,
        Guid orderId,
        CancellationToken cancellationToken = default)
    {
        var order = await LoadOrderWithOwnershipCheckAsync(userId, isAdmin, orderId, cancellationToken);
        var owner = await db.Users.AsNoTracking()
            .FirstOrDefaultAsync(u => u.Id == order.UserId, cancellationToken);
        var pdfBytes = invoicePdfGenerator.Generate(order, owner?.Email ?? "customer@torq.dev");
        return (pdfBytes, $"{order.OrderNumber}.pdf");
    }

    private async Task<Order> LoadOrderWithOwnershipCheckAsync(
        Guid userId,
        bool isAdmin,
        Guid orderId,
        CancellationToken cancellationToken)
    {
        var order = await db.Orders
            .AsNoTracking()
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken)
            ?? throw ResourceNotFoundException.OrderById(orderId);

        if (!faultOptions.DisableOrderOwnership && !isAdmin && order.UserId != userId)
        {
            throw new ForbiddenAccessException("You do not have permission to access this order.");
        }

        return order;
    }

    private static string ComputeRequestHash(ShippingAddressDto address, string paymentMethod)
    {
        var normalized = JsonSerializer.Serialize(new
        {
            recipient = address.RecipientName.Trim(),
            phone = address.Phone.Trim(),
            city = address.City.Trim(),
            street = address.StreetAddress.Trim(),
            postal = address.PostalCode.Trim(),
            paymentMethod = paymentMethod.Trim().ToLowerInvariant()
        }, JsonOptions);
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(normalized)));
    }

    private static OrderDetailDto MapDetail(Order order, ShippingAddressDto address) =>
        new(
            order.Id,
            order.OrderNumber,
            order.Status.ToString().ToLowerInvariant(),
            order.Subtotal,
            order.TaxAmount,
            order.ShippingAmount,
            order.TotalAmount,
            order.Currency,
            address,
            order.PaymentReference,
            $"/api/v1/orders/{order.Id}/invoice",
            order.Items.Select(i => new OrderItemDto(
                i.Id,
                i.ProductId,
                i.ProductSku,
                i.ProductName,
                i.UnitPrice,
                i.Quantity,
                i.LineTotal)).ToList(),
            order.CreatedAt);
}
