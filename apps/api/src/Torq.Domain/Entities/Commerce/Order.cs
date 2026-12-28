using Torq.Domain.Enums;
using Torq.Domain.Exceptions;
using Torq.Domain.Services;

namespace Torq.Domain.Entities;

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
        IEnumerable<OrderItem> items,
        Guid? id = null)
    {
        var now = DateTimeOffset.UtcNow;
        var order = new Order
        {
            Id = id ?? Guid.CreateVersion7(),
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

    /// <summary>Validates and applies an order lifecycle transition via <see cref="OrderStateMachine"/>.</summary>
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
