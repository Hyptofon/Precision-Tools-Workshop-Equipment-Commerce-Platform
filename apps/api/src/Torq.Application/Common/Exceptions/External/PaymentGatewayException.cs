using Torq.Domain.Constants;

namespace Torq.Application.Common.Exceptions.External;

public sealed class PaymentGatewayException(string message)
    : TorqApplicationException(message, TorqErrorCodes.PaymentGatewayError);
