using MediatR;
using Torq.Application.Common.Exceptions.Resources;
using Torq.Application.Common.Interfaces;

namespace Torq.Application.Features.Orders.Checkout;

public sealed class CheckoutCommandHandler(IOrderService orderService)
    : IRequestHandler<CheckoutCommand, CheckoutExecutionResult>
{
    public Task<CheckoutExecutionResult> Handle(CheckoutCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.IdempotencyKey))
        {
            throw UnprocessableEntityException.IdempotencyKeyMissing();
        }

        return orderService.CheckoutAsync(
            request.UserId,
            request.IdempotencyKey.Trim(),
            request.ShippingAddress,
            request.PaymentMethod.Trim().ToLowerInvariant(),
            cancellationToken);
    }
}
