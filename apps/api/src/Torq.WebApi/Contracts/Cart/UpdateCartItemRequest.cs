namespace Torq.WebApi.Contracts.Cart;

/// <summary>Request payload for updating the quantity of a cart line item.</summary>
/// <param name="Quantity">New quantity (1–99).</param>
public sealed record UpdateCartItemRequest(int Quantity);
