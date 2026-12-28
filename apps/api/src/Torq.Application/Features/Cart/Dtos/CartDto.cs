namespace Torq.Application.Features.Cart.Dtos;

/// <summary>Shopping cart snapshot with authoritative server-side totals.</summary>
public sealed record CartDto(
    IReadOnlyList<CartItemDto> Items,
    decimal Subtotal,
    decimal TaxAmount,
    decimal ShippingAmount,
    decimal TotalAmount,
    string Currency);
