namespace Torq.WebApi.Contracts.Cart;

/// <summary>HTTP response representation of a shopping cart line item.</summary>
public sealed record CartItemResponse(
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
