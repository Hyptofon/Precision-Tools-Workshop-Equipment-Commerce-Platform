using Torq.Application.Common.Exceptions.External;
using Torq.Application.Common.Interfaces;

namespace Torq.Infrastructure.Commerce;

/// <summary>
/// Deterministic payment adapter for Committed v1. Fails with <see cref="PaymentGatewayException"/>
/// when <see cref="FaultInjectionOptions.PaymentGateway500"/> is enabled in Testing.
/// </summary>
public sealed class SimulatedPaymentGateway(FaultInjectionOptions faultOptions) : IPaymentGateway
{
    public Task<string> ChargeAsync(
        string orderNumber,
        decimal amount,
        string currency,
        string paymentMethod,
        CancellationToken cancellationToken = default)
    {
        if (faultOptions.PaymentGateway500)
        {
            throw new PaymentGatewayException("Payment gateway returned HTTP 502 (fault injection enabled).");
        }

        var reference = $"PAY-{orderNumber}-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";
        return Task.FromResult(reference);
    }
}
