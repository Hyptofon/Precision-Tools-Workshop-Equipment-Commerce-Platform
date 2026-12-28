namespace Torq.Application.Common.Interfaces;

/// <summary>Adapter boundary for external payment processing.</summary>
public interface IPaymentGateway
{
    /// <summary>Charges <paramref name="amount"/> in <paramref name="currency"/> for <paramref name="orderNumber"/>.</summary>
    Task<string> ChargeAsync(string orderNumber, decimal amount, string currency, string paymentMethod, CancellationToken cancellationToken = default);
}
