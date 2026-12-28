using Torq.Domain.Constants;

namespace Torq.Application.Common.Exceptions.Auth;

public sealed class ForbiddenAccessException(string message = "Access to this resource is forbidden.")
    : TorqApplicationException(message, TorqErrorCodes.Forbidden);
