using Torq.Domain.Constants;

namespace Torq.Application.Common.Exceptions.Resources;

public sealed class ResourceNotFoundException(string message)
    : TorqApplicationException(message, TorqErrorCodes.ResourceNotFound);
