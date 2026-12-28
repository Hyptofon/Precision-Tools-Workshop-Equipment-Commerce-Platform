using Torq.Application.Features.Cart.Dtos;
using Torq.Application.Features.Orders.Dtos;
using Torq.Domain.Entities;

namespace Torq.Application.Common.Interfaces;

/// <summary>Persistence port for the authenticated user's server-side shopping cart.</summary>
public interface ICartService
{
    /// <summary>Returns the user's cart with authoritative server-side pricing totals.</summary>
    Task<CartDto> GetCartAsync(Guid userId, CancellationToken cancellationToken = default);

    /// <summary>Adds a product quantity to the cart after verifying the product is active and has sufficient stock.</summary>
    Task<CartDto> AddItemAsync(Guid userId, Guid productId, int quantity, CancellationToken cancellationToken = default);

    /// <summary>Updates the quantity of an existing cart item owned by <paramref name="userId"/>.</summary>
    Task<CartDto> UpdateItemQuantityAsync(Guid userId, Guid itemId, int quantity, CancellationToken cancellationToken = default);

    /// <summary>Removes a single item owned by <paramref name="userId"/> from the cart.</summary>
    Task RemoveItemAsync(Guid userId, Guid itemId, CancellationToken cancellationToken = default);

    /// <summary>Removes all items from the user's cart.</summary>
    Task ClearCartAsync(Guid userId, CancellationToken cancellationToken = default);
}

/// <summary>Result of processing a checkout request, indicating whether a saved idempotent response was replayed.</summary>
public sealed record CheckoutExecutionResult(OrderDetailDto Order, bool Replayed, int StatusCode);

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

/// <summary>Adapter boundary for external payment processing.</summary>
public interface IPaymentGateway
{
    /// <summary>Charges <paramref name="amount"/> in <paramref name="currency"/> for <paramref name="orderNumber"/>.</summary>
    Task<string> ChargeAsync(string orderNumber, decimal amount, string currency, string paymentMethod, CancellationToken cancellationToken = default);
}

/// <summary>Generates downloadable PDF invoice documents for completed orders.</summary>
public interface IInvoicePdfGenerator
{
    /// <summary>Renders a PDF invoice byte array for the given <paramref name="order"/>.</summary>
    byte[] Generate(Order order, string customerEmail);
}

/// <summary>Delivers transactional emails via SMTP (Mailpit in dev/QA).</summary>
public interface IEmailSender
{
    /// <summary>Sends an email with both HTML and plain-text bodies.</summary>
    Task SendAsync(string toEmail, string subject, string htmlBody, string textBody, CancellationToken cancellationToken = default);
}
