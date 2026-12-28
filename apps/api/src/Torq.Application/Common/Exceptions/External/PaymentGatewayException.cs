using Torq.Domain.Constants;

namespace Torq.Application.Common.Exceptions.External;

/// <summary>Thrown when the external payment gateway adapter rejects or times out during checkout.</summary>
public sealed class PaymentGatewayException(string message)
    : TorqApplicationException(message, TorqErrorCodes.PaymentGatewayError);
