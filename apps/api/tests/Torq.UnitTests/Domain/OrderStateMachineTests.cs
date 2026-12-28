using FluentAssertions;
using Torq.Domain.Enums;
using Torq.Domain.Services;
using Xunit;

namespace Torq.UnitTests.Domain;

public sealed class OrderStateMachineTests
{
    [Theory]
    [InlineData(OrderStatus.Paid, OrderStatus.Processing)]
    [InlineData(OrderStatus.Paid, OrderStatus.Cancelled)]
    [InlineData(OrderStatus.Processing, OrderStatus.Shipped)]
    [InlineData(OrderStatus.Processing, OrderStatus.Cancelled)]
    [InlineData(OrderStatus.Shipped, OrderStatus.Delivered)]
    public void CanTransition_AllowedPaths_ReturnsTrue(OrderStatus from, OrderStatus to)
    {
        OrderStateMachine.CanTransition(from, to).Should().BeTrue();
    }

    [Theory]
    [InlineData(OrderStatus.Paid, OrderStatus.Delivered)]
    [InlineData(OrderStatus.Paid, OrderStatus.Shipped)]
    [InlineData(OrderStatus.Shipped, OrderStatus.Cancelled)]
    [InlineData(OrderStatus.Delivered, OrderStatus.Cancelled)]
    [InlineData(OrderStatus.Cancelled, OrderStatus.Paid)]
    [InlineData(OrderStatus.Delivered, OrderStatus.Paid)]
    public void CanTransition_DisallowedPaths_ReturnsFalse(OrderStatus from, OrderStatus to)
    {
        OrderStateMachine.CanTransition(from, to).Should().BeFalse();
    }
}
