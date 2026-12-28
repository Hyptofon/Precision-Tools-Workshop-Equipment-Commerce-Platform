using FluentValidation;

namespace Torq.Application.Features.Orders.Checkout;

public sealed class CheckoutCommandValidator : AbstractValidator<CheckoutCommand>
{
    private static readonly string[] AllowedPaymentMethods = ["card", "bank_transfer", "cod"];

    public CheckoutCommandValidator()
    {
        RuleFor(x => x.ShippingAddress).NotNull();
        When(x => x.ShippingAddress is not null, () =>
        {
            RuleFor(x => x.ShippingAddress.RecipientName).NotEmpty().MaximumLength(150);
            RuleFor(x => x.ShippingAddress.Phone).NotEmpty().MaximumLength(32);
            RuleFor(x => x.ShippingAddress.City).NotEmpty().MaximumLength(100);
            RuleFor(x => x.ShippingAddress.StreetAddress).NotEmpty().MaximumLength(250);
            RuleFor(x => x.ShippingAddress.PostalCode).NotEmpty().MaximumLength(20);
        });
        RuleFor(x => x.PaymentMethod)
            .NotEmpty()
            .Must(m => AllowedPaymentMethods.Contains(m.Trim().ToLowerInvariant()))
            .WithMessage("paymentMethod must be one of: card, bank_transfer, cod.");
    }
}
