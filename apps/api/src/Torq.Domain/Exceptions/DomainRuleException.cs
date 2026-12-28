using Torq.Domain.Constants;

namespace Torq.Domain.Exceptions;

/// <summary>Raised when a business rule or input invariant in the domain layer is violated.</summary>
public sealed class DomainRuleException(string message, string errorCode = TorqErrorCodes.ValidationError)
    : TorqDomainException(message, errorCode);
