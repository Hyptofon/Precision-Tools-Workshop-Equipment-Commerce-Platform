using Torq.Domain.Enums;

namespace Torq.Domain.Services;

public sealed record OrderPricingBreakdown(
    decimal Subtotal,
    decimal TaxAmount,
    decimal ShippingAmount,
    decimal TotalAmount);

public static class OrderPricingCalculator
{
    public const decimal VatRate = 0.20m;
    public const decimal FreeShippingThreshold = 5000.00m;
    public const decimal StandardShippingFee = 150.00m;
    public const string DefaultCurrency = "UAH";

    public static decimal RoundMoney(decimal value) =>
        decimal.Round(value, 2, MidpointRounding.AwayFromZero);

    public static OrderPricingBreakdown Calculate(IEnumerable<(decimal UnitPrice, int Quantity)> items)
    {
        var subtotal = 0m;
        foreach (var (unitPrice, quantity) in items)
        {
            if (unitPrice <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(items), "Unit price must be greater than zero.");
            }
            if (quantity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(items), "Quantity must be greater than zero.");
            }

            subtotal += RoundMoney(unitPrice * quantity);
        }

        subtotal = RoundMoney(subtotal);
        var taxAmount = RoundMoney(subtotal * VatRate);
        var shippingAmount = subtotal == 0m || subtotal >= FreeShippingThreshold
            ? 0.00m
            : StandardShippingFee;
        var totalAmount = RoundMoney(subtotal + taxAmount + shippingAmount);

        return new OrderPricingBreakdown(subtotal, taxAmount, shippingAmount, totalAmount);
    }
}

public static class OrderStateMachine
{
    private static readonly IReadOnlyDictionary<OrderStatus, OrderStatus[]> AllowedTransitions =
        new Dictionary<OrderStatus, OrderStatus[]>
        {
            [OrderStatus.Paid] = [OrderStatus.Processing, OrderStatus.Cancelled],
            [OrderStatus.Processing] = [OrderStatus.Shipped, OrderStatus.Cancelled],
            [OrderStatus.Shipped] = [OrderStatus.Delivered],
            [OrderStatus.Delivered] = [],
            [OrderStatus.Cancelled] = []
        };

    public static bool CanTransition(OrderStatus from, OrderStatus to) =>
        AllowedTransitions.TryGetValue(from, out var allowed) && allowed.Contains(to);
}
