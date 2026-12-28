using FluentAssertions;
using Torq.Domain.Entities;
using Torq.Domain.Enums;
using Torq.Domain.Exceptions;
using Torq.Domain.Services;
using Xunit;

namespace Torq.UnitTests.Domain;

public sealed class OrderTests
{
    private static Order CreateSample() =>
        Order.Create(
            orderNumber: "TRQ-2026-0001",
            userId: Guid.NewGuid(),
            pricing: new OrderPricingBreakdown(1000m, 200m, 150m, 1350m),
            shippingAddressJson: "{}",
            paymentReference: "PAY-001",
            items: []);

    [Fact]
    public void Create_InitializesOrderAsPaidInDefaultCurrency()
    {
        var order = CreateSample();

        order.Status.Should().Be(OrderStatus.Paid);
        order.Currency.Should().Be(OrderPricingCalculator.DefaultCurrency);
        order.TotalAmount.Should().Be(1350m);
    }

    [Fact]
    public void TransitionTo_ValidStatus_UpdatesStatus()
    {
        var order = CreateSample();

        order.TransitionTo(OrderStatus.Processing);
        order.TransitionTo(OrderStatus.Shipped);

        order.Status.Should().Be(OrderStatus.Shipped);
    }

    [Fact]
    public void TransitionTo_InvalidStatus_ThrowsDomainRuleException()
    {
        var order = CreateSample();

        var act = () => order.TransitionTo(OrderStatus.Delivered);

        act.Should().Throw<DomainRuleException>();
        order.Status.Should().Be(OrderStatus.Paid);
    }
}
