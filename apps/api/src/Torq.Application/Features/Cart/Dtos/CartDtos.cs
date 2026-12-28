namespace Torq.Application.Features.Cart.Dtos;

/// <summary>Line item inside a server-calculated shopping cart.</summary>
public sealed record CartItemDto(
    Guid Id,
    Guid ProductId,
    string Sku,
    string Slug,
    string ProductName,
    decimal UnitPrice,
    int Quantity,
    int AvailableStock,
    decimal LineTotal,
    string ImageUrl,
    string ImageAlt);

/// <summary>Shopping cart snapshot with authoritative server-side totals.</summary>
public sealed record CartDto(
    IReadOnlyList<CartItemDto> Items,
    decimal Subtotal,
    decimal TaxAmount,
    decimal ShippingAmount,
    decimal TotalAmount,
    string Currency);
