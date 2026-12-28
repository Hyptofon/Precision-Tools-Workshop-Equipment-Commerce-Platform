using Torq.Domain.Constants;

namespace Torq.Application.Common.Exceptions.Auth;

/// <summary>Thrown when an authenticated user lacks the required role or does not own the target resource (IDOR/BOLA).</summary>
public sealed class ForbiddenAccessException(string message = "Access to this resource is forbidden.")
    : TorqApplicationException(message, TorqErrorCodes.Forbidden);
