using Torq.Application.Features.Orders.Dtos;

namespace Torq.Application.Common.Interfaces;

/// <summary>Transactional port handling idempotent checkout, order queries, and ownership-checked PDF invoicing.</summary>
public interface IOrderService
{
    /// <summary>
    /// Executes checkout atomically: checks idempotency, deducts stock via conditional SQL UPDATE,
    /// charges <see cref="IPaymentGateway"/>, persists order + outbox event + idempotency record,
    /// clears cart, and invalidates Redis cache after commit.
    /// </summary>
    Task<CheckoutExecutionResult> CheckoutAsync(
        Guid userId,
        string idempotencyKey,
        ShippingAddressDto shippingAddress,
        string paymentMethod,
        CancellationToken cancellationToken = default);

    /// <summary>Lists orders owned by <paramref name="userId"/> ordered newest-first.</summary>
    Task<IReadOnlyList<OrderSummaryDto>> ListUserOrdersAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Returns order details enforcing ownership unless <paramref name="isAdmin"/> is <c>true</c>.</summary>
    Task<OrderDetailDto> GetOrderByIdAsync(Guid userId, bool isAdmin, Guid orderId, CancellationToken cancellationToken = default);

    /// <summary>Generates a PDF invoice for an order after verifying ownership or admin role.</summary>
    Task<(byte[] Content, string FileName)> GenerateInvoicePdfAsync(Guid userId, bool isAdmin, Guid orderId, CancellationToken cancellationToken = default);
}
