using Torq.Domain.Constants;

namespace Torq.Domain.Exceptions;

public sealed class ConflictException(string message, string errorCode = TorqErrorCodes.ConcurrencyConflict)
    : TorqDomainException(message, errorCode, 409)
{
    public static ConflictException EmailAlreadyExists(string email) =>
        new($"An account with email '{email}' already exists.", TorqErrorCodes.EmailAlreadyExists);
}
