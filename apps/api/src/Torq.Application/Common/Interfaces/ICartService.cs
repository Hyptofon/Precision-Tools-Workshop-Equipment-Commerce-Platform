using Torq.Application.Features.Cart.Dtos;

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
