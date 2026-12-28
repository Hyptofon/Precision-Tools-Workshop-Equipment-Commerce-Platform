using Torq.Domain.Enums;
using Torq.Domain.Exceptions;
using Torq.Domain.Services;

namespace Torq.Domain.Entities;

public sealed class Cart
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public ICollection<CartItem> Items { get; private set; } = new List<CartItem>();

    private Cart() { }

    public static Cart Create(Guid userId) => new()
    {
        Id = Guid.CreateVersion7(),
        UserId = userId,
        UpdatedAt = DateTimeOffset.UtcNow
    };

    public void Touch() => UpdatedAt = DateTimeOffset.UtcNow;
}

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

public sealed class Order
{
    public Guid Id { get; private set; }
    public string OrderNumber { get; private set; } = string.Empty;
    public Guid UserId { get; private set; }
    public OrderStatus Status { get; private set; }
    public decimal Subtotal { get; private set; }
    public decimal TaxAmount { get; private set; }
    public decimal ShippingAmount { get; private set; }
    public decimal TotalAmount { get; private set; }
    public string Currency { get; private set; } = OrderPricingCalculator.DefaultCurrency;
    public string ShippingAddressJson { get; private set; } = "{}";
    public string PaymentReference { get; private set; } = string.Empty;
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public ICollection<OrderItem> Items { get; private set; } = new List<OrderItem>();

    private Order() { }

    public static Order Create(
        string orderNumber,
        Guid userId,
        OrderPricingBreakdown pricing,
        string shippingAddressJson,
        string paymentReference,
        IEnumerable<OrderItem> items)
    {
        var now = DateTimeOffset.UtcNow;
        var order = new Order
        {
            Id = Guid.CreateVersion7(),
            OrderNumber = orderNumber,
            UserId = userId,
            Status = OrderStatus.Paid,
            Subtotal = pricing.Subtotal,
            TaxAmount = pricing.TaxAmount,
            ShippingAmount = pricing.ShippingAmount,
            TotalAmount = pricing.TotalAmount,
            Currency = OrderPricingCalculator.DefaultCurrency,
            ShippingAddressJson = shippingAddressJson,
            PaymentReference = paymentReference,
            CreatedAt = now,
            UpdatedAt = now
        };

        foreach (var item in items)
        {
            order.Items.Add(item);
        }

        return order;
    }

    public void TransitionTo(OrderStatus newStatus)
    {
        if (!OrderStateMachine.CanTransition(Status, newStatus))
        {
            throw new DomainRuleException(
                $"Cannot transition order '{OrderNumber}' from '{Status}' to '{newStatus}'.");
        }

        Status = newStatus;
        UpdatedAt = DateTimeOffset.UtcNow;
    }
}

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
