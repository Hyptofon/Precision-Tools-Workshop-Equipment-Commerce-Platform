using Torq.Domain.Exceptions;

namespace Torq.Domain.Entities;

/// <summary>Line item linking a product and positive quantity inside a <see cref="Cart"/>.</summary>
public sealed class CartItem
{
    public Guid Id { get; private set; }
    public Guid CartId { get; private set; }
    public Guid ProductId { get; private set; }
    public int Quantity { get; private set; }
    public DateTimeOffset AddedAt { get; private set; }

    public Cart Cart { get; private set; } = null!;
    public Product Product { get; private set; } = null!;

    private CartItem() { }

    public static CartItem Create(Guid cartId, Guid productId, int quantity)
    {
        if (quantity <= 0)
            throw new DomainRuleException("Quantity must be greater than zero.");

        return new CartItem
        {
            Id = Guid.CreateVersion7(),
            CartId = cartId,
            ProductId = productId,
            Quantity = quantity,
            AddedAt = DateTimeOffset.UtcNow
        };
    }

    public void SetQuantity(int quantity)
    {
        if (quantity <= 0)
            throw new DomainRuleException("Quantity must be greater than zero.");

        Quantity = quantity;
    }
}
