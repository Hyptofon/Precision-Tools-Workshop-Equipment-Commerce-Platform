namespace Torq.WebApi.Contracts.Cart;

/// <summary>Request payload for adding a product to the authenticated user's cart.</summary>
/// <param name="ProductId">Identifier of the active product.</param>
/// <param name="Quantity">Units to add (1–99).</param>
public sealed record AddCartItemRequest(Guid ProductId, int Quantity);

/// <summary>Request payload for updating the quantity of a cart line item.</summary>
/// <param name="Quantity">New quantity (1–99).</param>
public sealed record UpdateCartItemRequest(int Quantity);
