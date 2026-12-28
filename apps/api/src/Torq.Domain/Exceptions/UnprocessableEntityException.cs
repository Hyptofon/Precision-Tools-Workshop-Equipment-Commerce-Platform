using Torq.Domain.Constants;

namespace Torq.Domain.Exceptions;

public sealed class UnprocessableEntityException(string message, string errorCode)
    : TorqDomainException(message, errorCode, 422);
