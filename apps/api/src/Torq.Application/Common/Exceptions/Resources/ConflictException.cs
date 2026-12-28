using Torq.Domain.Constants;

namespace Torq.Application.Common.Exceptions.Resources;

public sealed class ConflictException(string message, string errorCode = TorqErrorCodes.ConcurrencyConflict)
    : TorqApplicationException(message, errorCode)
{
    public static ConflictException EmailAlreadyExists(string email) =>
        new($"An account with email '{email}' already exists.", TorqErrorCodes.EmailAlreadyExists);
}
