using Torq.Application.Features.Admin.Dtos;
using Torq.Application.Features.Catalog.Dtos;
using Torq.Domain.Enums;

namespace Torq.Application.Common.Interfaces;

/// <summary>
/// Privileged backoffice operations for managing catalog products, order statuses, and audit history.
/// Every catalog mutation and order cancellation records an immutable audit event and invalidates Redis caches post-commit.
/// </summary>
public interface IAdminService
{
    /// <summary>Creates a new active catalog product, records an audit event, and invalidates catalog Redis caches.</summary>
    Task<ProductDetailDto> CreateProductAsync(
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
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Updates an existing product using optimistic concurrency (<paramref name="expectedVersion"/>),
    /// records an audit event, and invalidates catalog Redis caches post-commit.
    /// </summary>
    Task<ProductDetailDto> UpdateProductAsync(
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
        CancellationToken cancellationToken = default);

    /// <summary>Soft-deactivates a product (<c>is_active = false</c>), records an audit event, and invalidates catalog Redis caches.</summary>
    Task DeactivateProductAsync(
        Guid actorUserId,
        string traceId,
        Guid productId,
        CancellationToken cancellationToken = default);

    /// <summary>Returns a paginated list of all orders across all customers, optionally filtered by status.</summary>
    Task<PagedResultDto<AdminOrderSummaryDto>> ListOrdersAsync(
        OrderStatus? status,
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// Validates and applies an order lifecycle status transition via <see cref="Torq.Domain.Services.OrderStateMachine"/>.
    /// Restores stock atomically and invalidates Redis on <see cref="OrderStatus.Cancelled"/>; queues an outbox email
    /// for <see cref="OrderStatus.Shipped"/> and <see cref="OrderStatus.Cancelled"/>.
    /// </summary>
    Task<AdminOrderSummaryDto> UpdateOrderStatusAsync(
        Guid actorUserId,
        string traceId,
        Guid orderId,
        OrderStatus newStatus,
        CancellationToken cancellationToken = default);

    /// <summary>Returns a paginated, newest-first view of immutable administrative audit events.</summary>
    Task<PagedResultDto<AuditEventDto>> ListAuditLogsAsync(
        int page,
        int pageSize,
        CancellationToken cancellationToken = default);
}
