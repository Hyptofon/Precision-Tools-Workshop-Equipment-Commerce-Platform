using FluentAssertions;
using Torq.Application.Features.Orders.Checkout;
using Torq.Application.Features.Orders.Dtos;
using Xunit;

namespace Torq.UnitTests.Application;

public sealed class CheckoutCommandValidatorTests
{
    private readonly CheckoutCommandValidator _validator = new();

    private static ShippingAddressDto ValidAddress() =>
        new("Olena Koval", "+380501112233", "Kyiv", "Khreshchatyk St, 1", "01001");

    [Theory]
    [InlineData("card")]
    [InlineData("bank_transfer")]
    [InlineData("cod")]
    public void Validate_AllowedPaymentMethods_Passes(string method)
    {
        var cmd = new CheckoutCommand(Guid.NewGuid(), "key-1", ValidAddress(), method);

        _validator.Validate(cmd).IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_UnsupportedPaymentMethod_Fails()
    {
        var cmd = new CheckoutCommand(Guid.NewGuid(), "key-1", ValidAddress(), "crypto");

        _validator.Validate(cmd).Errors.Should().Contain(e => e.PropertyName == nameof(CheckoutCommand.PaymentMethod));
    }

    [Fact]
    public void Validate_NullShippingAddress_Fails()
    {
        var cmd = new CheckoutCommand(Guid.NewGuid(), "key-1", null!, "card");

        _validator.Validate(cmd).Errors.Should().Contain(e => e.PropertyName == nameof(CheckoutCommand.ShippingAddress));
    }
}
