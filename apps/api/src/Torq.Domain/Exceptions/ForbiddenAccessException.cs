using Torq.Domain.Constants;

namespace Torq.Domain.Exceptions;

public sealed class ForbiddenAccessException(string message = "Access to this resource is forbidden.")
    : TorqDomainException(message, TorqErrorCodes.Forbidden, 403);
