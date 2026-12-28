using Torq.Domain.Exceptions;
using Torq.Domain.Services;

namespace Torq.Domain.Entities;

public sealed class OrderItem
{
    public Guid Id { get; private set; }
    public Guid OrderId { get; private set; }
    public Guid ProductId { get; private set; }
    public string ProductSku { get; private set; } = string.Empty;
    public string ProductName { get; private set; } = string.Empty;
    public decimal UnitPrice { get; private set; }
    public int Quantity { get; private set; }
    public decimal LineTotal { get; private set; }

    public Order Order { get; private set; } = null!;

    private OrderItem() { }

    /// <summary>Captures an immutable SKU, name, and price snapshot at checkout time.</summary>
    public static OrderItem CreateSnapshot(Guid orderId, Product product, int quantity)
    {
        if (quantity <= 0)
            throw new DomainRuleException("Quantity must be greater than zero.");

        var unitPrice = OrderPricingCalculator.RoundMoney(product.Price);
        return new OrderItem
        {
            Id = Guid.CreateVersion7(),
            OrderId = orderId,
            ProductId = product.Id,
            ProductSku = product.Sku,
            ProductName = product.Name,
            UnitPrice = unitPrice,
            Quantity = quantity,
            LineTotal = OrderPricingCalculator.RoundMoney(unitPrice * quantity)
        };
    }
}
