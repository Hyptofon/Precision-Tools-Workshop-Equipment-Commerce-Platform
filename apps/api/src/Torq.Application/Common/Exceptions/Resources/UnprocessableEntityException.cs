using Torq.Domain.Constants;

namespace Torq.Application.Common.Exceptions.Resources;

/// <summary>Thrown for semantically invalid requests such as missing or mismatched idempotency keys.</summary>
public sealed class UnprocessableEntityException(string message, string errorCode)
    : TorqApplicationException(message, errorCode);
