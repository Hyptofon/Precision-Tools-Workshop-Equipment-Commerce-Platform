using Torq.Domain.Constants;

namespace Torq.Domain.Exceptions;

public sealed class ResourceNotFoundException(string message)
    : TorqDomainException(message, TorqErrorCodes.ResourceNotFound, 404);
