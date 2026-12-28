using System.Data;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Torq.Application.Common.Exceptions.Resources;
using Torq.Application.Common.Interfaces;
using Torq.Application.Features.Admin.Dtos;
using Torq.Application.Features.Catalog.Dtos;
using Torq.Domain.Constants;
using Torq.Domain.Entities;
using Torq.Domain.Enums;
using Torq.Infrastructure.Persistence;

namespace Torq.Infrastructure.Admin;

/// <summary>
/// Implements privileged backoffice mutations with optimistic concurrency on products,
/// atomic stock restoration on order cancellation, immutable audit events, outbox notifications,
/// and post-commit Redis namespace cache invalidation.
/// </summary>
public sealed class AdminService(
    TorqDbContext db,
    ICacheService cache,
    FaultInjectionOptions faultOptions,
    ILogger<AdminService> logger) : IAdminService
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    public async Task<ProductDetailDto> CreateProductAsync(
        Guid actorUserId,
        string traceId,
        string sku,
        string slug,
        string name,
        string shortDescription,
        string description,
        decimal price,
        int stockQuantity,
        Guid categoryId,
        Guid brandId,
        string imageUrl,
        string imageAlt,
        CancellationToken cancellationToken = default)
    {
        var normalizedSku = sku.Trim().ToUpperInvariant();
        var normalizedSlug = slug.Trim().ToLowerInvariant();

        var category = await db.Categories.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == categoryId, cancellationToken)
            ?? throw ResourceNotFoundException.CategoryById(categoryId);

        var brand = await db.Brands.AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == brandId, cancellationToken)
            ?? throw ResourceNotFoundException.BrandById(brandId);

        if (await db.Products.AnyAsync(p => p.Sku == normalizedSku, cancellationToken))
        {
            throw ConflictException.ProductSkuExists(normalizedSku);
        }

        if (await db.Products.AnyAsync(p => p.Slug == normalizedSlug, cancellationToken))
        {
            throw ConflictException.ProductSlugExists(normalizedSlug);
        }

        var product = Product.Create(
            normalizedSku,
            normalizedSlug,
            name,
            shortDescription,
            description,
            price,
            stockQuantity,
            categoryId,
            brandId,
            imageUrl,
            imageAlt);

        var diffJson = JsonSerializer.Serialize(new
        {
            sku = product.Sku,
            slug = product.Slug,
            price = product.Price,
            stockQuantity = product.StockQuantity,
            isActive = product.IsActive
        }, JsonOptions);

        await db.Products.AddAsync(product, cancellationToken);
        await db.AuditEvents.AddAsync(
            AuditEvent.Create(actorUserId, "product.created", "Product", product.Id.ToString(), diffJson, traceId),
            cancellationToken);

        await db.SaveChangesAsync(cancellationToken);
        await InvalidateCatalogCachesAsync([product.Slug], cancellationToken);

        return MapProductDetail(product, category.Name, category.Slug, brand.Name, brand.Slug);
    }

    public async Task<ProductDetailDto> UpdateProductAsync(
        Guid actorUserId,
        string traceId,
        Guid productId,
        long expectedVersion,
        string name,
        string shortDescription,
        string description,
        decimal price,
        int stockQuantity,
        Guid categoryId,
        Guid brandId,
        string imageUrl,
        string imageAlt,
        bool isActive,
        CancellationToken cancellationToken = default)
    {
        var product = await db.Products
            .FirstOrDefaultAsync(p => p.Id == productId, cancellationToken)
            ?? throw ResourceNotFoundException.ProductById(productId);

        if (product.Version != expectedVersion)
        {
            throw ConflictException.ProductVersionConflict(productId, expectedVersion, product.Version);
        }

        var category = await db.Categories.AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == categoryId, cancellationToken)
            ?? throw ResourceNotFoundException.CategoryById(categoryId);

        var brand = await db.Brands.AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == brandId, cancellationToken)
            ?? throw ResourceNotFoundException.BrandById(brandId);

        var before = new
        {
            name = product.Name,
            price = product.Price,
            stockQuantity = product.StockQuantity,
            isActive = product.IsActive,
            version = product.Version
        };

        product.UpdateDetails(
            name,
            shortDescription,
            description,
            price,
            stockQuantity,
            categoryId,
            brandId,
            imageUrl,
            imageAlt,
            isActive);

        var diffJson = JsonSerializer.Serialize(new
        {
            before,
            after = new
            {
                name = product.Name,
                price = product.Price,
                stockQuantity = product.StockQuantity,
                isActive = product.IsActive,
                version = product.Version
            }
        }, JsonOptions);

        await db.AuditEvents.AddAsync(
            AuditEvent.Create(actorUserId, "product.updated", "Product", product.Id.ToString(), diffJson, traceId),
            cancellationToken);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateConcurrencyException)
        {
            // Another admin or concurrent checkout incremented version between read and write.
            var currentVersion = await db.Products.AsNoTracking()
                .Where(p => p.Id == productId)
                .Select(p => p.Version)
                .FirstOrDefaultAsync(cancellationToken);
            throw ConflictException.ProductVersionConflict(productId, expectedVersion, currentVersion);
        }

        await InvalidateCatalogCachesAsync([product.Slug], cancellationToken);

        return MapProductDetail(product, category.Name, category.Slug, brand.Name, brand.Slug);
    }

    public async Task DeactivateProductAsync(
        Guid actorUserId,
        string traceId,
        Guid productId,
        CancellationToken cancellationToken = default)
    {
        var product = await db.Products
            .FirstOrDefaultAsync(p => p.Id == productId, cancellationToken)
            ?? throw ResourceNotFoundException.ProductById(productId);

        var wasActive = product.IsActive;
        product.Deactivate();

        var diffJson = JsonSerializer.Serialize(new
        {
            sku = product.Sku,
            before = new { isActive = wasActive },
            after = new { isActive = false }
        }, JsonOptions);

        await db.AuditEvents.AddAsync(
            AuditEvent.Create(actorUserId, "product.deactivated", "Product", product.Id.ToString(), diffJson, traceId),
            cancellationToken);

        await db.SaveChangesAsync(cancellationToken);
        await InvalidateCatalogCachesAsync([product.Slug], cancellationToken);
    }

    public async Task<PagedResultDto<AdminOrderSummaryDto>> ListOrdersAsync(
        OrderStatus? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = db.Orders.AsNoTracking();
        if (status.HasValue)
        {
            query = query.Where(o => o.Status == status.Value);
        }

        var totalCount = await query.CountAsync(cancellationToken);
        var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize);

        var items = await (
            from o in query
            join u in db.Users.AsNoTracking() on o.UserId equals u.Id
            orderby o.CreatedAt descending
            select new AdminOrderSummaryDto(
                o.Id,
                o.OrderNumber,
                o.UserId,
                u.Email,
                o.Status.ToString().ToLowerInvariant(),
                o.TotalAmount,
                o.Currency,
                o.Items.Count,
                o.CreatedAt,
                o.UpdatedAt))
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return new PagedResultDto<AdminOrderSummaryDto>(items, page, pageSize, totalCount, totalPages);
    }

    public async Task<AdminOrderSummaryDto> UpdateOrderStatusAsync(
        Guid actorUserId,
        string traceId,
        Guid orderId,
        OrderStatus newStatus,
        CancellationToken cancellationToken = default)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken);

        var order = await db.Orders
            .Include(o => o.Items)
            .FirstOrDefaultAsync(o => o.Id == orderId, cancellationToken)
            ?? throw ResourceNotFoundException.OrderById(orderId);

        var previousStatus = order.Status;
        // Validates transition rules via OrderStateMachine; throws DomainRuleException (400) when invalid.
        order.TransitionTo(newStatus);

        var restoredSlugs = new List<string>();
        if (newStatus == OrderStatus.Cancelled)
        {
            var productIds = order.Items.Select(i => i.ProductId).Distinct().ToList();
            var slugMap = await db.Products.AsNoTracking()
                .Where(p => productIds.Contains(p.Id))
                .ToDictionaryAsync(p => p.Id, p => p.Slug, cancellationToken);

            // Order by ProductId to avoid lock-ordering deadlocks during concurrent checkouts/cancellations.
            foreach (var item in order.Items.OrderBy(i => i.ProductId))
            {
                await db.Database.ExecuteSqlInterpolatedAsync(
                    $"""
                    UPDATE products
                    SET stock_quantity = stock_quantity + {item.Quantity},
                        version = version + 1
                    WHERE id = {item.ProductId}
                    """,
                    cancellationToken);

                if (slugMap.TryGetValue(item.ProductId, out var slug))
                {
                    restoredSlugs.Add(slug);
                }
            }
        }

        var customerEmail = await db.Users.AsNoTracking()
            .Where(u => u.Id == order.UserId)
            .Select(u => u.Email)
            .FirstOrDefaultAsync(cancellationToken) ?? string.Empty;

        var diffJson = JsonSerializer.Serialize(new
        {
            orderNumber = order.OrderNumber,
            previousStatus = previousStatus.ToString().ToLowerInvariant(),
            newStatus = newStatus.ToString().ToLowerInvariant(),
            stockRestored = newStatus == OrderStatus.Cancelled
        }, JsonOptions);

        await db.AuditEvents.AddAsync(
            AuditEvent.Create(actorUserId, "order.status_updated", "Order", order.Id.ToString(), diffJson, traceId),
            cancellationToken);

        if (newStatus is OrderStatus.Shipped or OrderStatus.Cancelled)
        {
            var outboxPayload = JsonSerializer.Serialize(new
            {
                orderId = order.Id,
                orderNumber = order.OrderNumber,
                customerEmail,
                status = newStatus.ToString().ToLowerInvariant(),
                totalAmount = order.TotalAmount,
                currency = order.Currency
            }, JsonOptions);

            await db.OutboxMessages.AddAsync(
                OutboxMessage.Create("OrderStatusUpdated", outboxPayload),
                cancellationToken);
        }

        await db.SaveChangesAsync(cancellationToken);
        await transaction.CommitAsync(cancellationToken);

        if (restoredSlugs.Count > 0)
        {
            await InvalidateCatalogCachesAsync(restoredSlugs, cancellationToken);
        }

        return new AdminOrderSummaryDto(
            order.Id,
            order.OrderNumber,
            order.UserId,
            customerEmail,
            order.Status.ToString().ToLowerInvariant(),
            order.TotalAmount,
            order.Currency,
            order.Items.Count,
            order.CreatedAt,
            order.UpdatedAt);
    }

    public async Task<PagedResultDto<AuditEventDto>> ListAuditLogsAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken = default)
    {
        var query = db.AuditEvents.AsNoTracking();
        var totalCount = await query.CountAsync(cancellationToken);
        var totalPages = totalCount == 0 ? 0 : (int)Math.Ceiling(totalCount / (double)pageSize);

        var items = await query
            .OrderByDescending(a => a.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new AuditEventDto(
                a.Id,
                a.ActorUserId,
                a.Action,
                a.EntityType,
                a.EntityId,
                a.DiffJson,
                a.TraceId,
                a.CreatedAt))
            .ToListAsync(cancellationToken);

        return new PagedResultDto<AuditEventDto>(items, page, pageSize, totalCount, totalPages);
    }

    private async Task InvalidateCatalogCachesAsync(IEnumerable<string> slugs, CancellationToken cancellationToken)
    {
        if (faultOptions.SkipRedisInvalidation)
        {
            logger.LogWarning("event=fault_injection_skip_redis_invalidation source=admin");
            return;
        }

        await cache.IncrementCatalogVersionAsync(cancellationToken);
        foreach (var slug in slugs.Distinct(StringComparer.OrdinalIgnoreCase))
        {
            await cache.RemoveAsync(TorqCacheKeys.ProductBySlug(slug), cancellationToken);
        }
    }

    private static ProductDetailDto MapProductDetail(
        Product product,
        string categoryName,
        string categorySlug,
        string brandName,
        string brandSlug) =>
        new(
            product.Id,
            product.Sku,
            product.Slug,
            product.Name,
            product.ShortDescription,
            product.Description,
            product.Price,
            product.StockQuantity,
            product.StockQuantity > 0,
            categoryName,
            categorySlug,
            brandName,
            brandSlug,
            product.ImageUrl,
            product.ImageAlt,
            product.Version,
            product.UpdatedAt);
}
