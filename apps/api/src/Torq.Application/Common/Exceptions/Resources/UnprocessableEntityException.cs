using Torq.Domain.Constants;

namespace Torq.Application.Common.Exceptions.Resources;

/// <summary>Thrown for semantically invalid requests such as missing or mismatched idempotency keys.</summary>
public sealed class UnprocessableEntityException(string message, string errorCode)
    : TorqApplicationException(message, errorCode)
{
    public static UnprocessableEntityException IdempotencyKeyMissing() =>
        new("The 'Idempotency-Key' header is required for checkout.", TorqErrorCodes.IdempotencyKeyMissing);

    public static UnprocessableEntityException IdempotencyPayloadMismatch() =>
        new("This 'Idempotency-Key' was already used with a different request payload.", TorqErrorCodes.IdempotencyPayloadMismatch);
}
