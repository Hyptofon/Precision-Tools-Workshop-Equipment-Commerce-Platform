using Torq.Domain.Constants;

namespace Torq.Domain.Exceptions;

public sealed class PaymentGatewayException(string message)
    : TorqDomainException(message, TorqErrorCodes.PaymentGatewayError, 502);
