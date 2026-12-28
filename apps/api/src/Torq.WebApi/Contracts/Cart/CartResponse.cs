namespace Torq.WebApi.Contracts.Cart;

/// <summary>HTTP response representation of a shopping cart with server-calculated totals.</summary>
public sealed record CartResponse(
    IReadOnlyList<CartItemResponse> Items,
    decimal Subtotal,
    decimal TaxAmount,
    decimal ShippingAmount,
    decimal TotalAmount,
    string Currency);
