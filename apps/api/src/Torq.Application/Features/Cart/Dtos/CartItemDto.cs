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
