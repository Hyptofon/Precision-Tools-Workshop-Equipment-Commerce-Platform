using Torq.Domain.Constants;

namespace Torq.Domain.Exceptions;

public sealed class DomainRuleException(string message, string errorCode = TorqErrorCodes.ValidationError)
    : TorqDomainException(message, errorCode, 400);
