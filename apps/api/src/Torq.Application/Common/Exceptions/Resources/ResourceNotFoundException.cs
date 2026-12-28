using Torq.Domain.Constants;

namespace Torq.Application.Common.Exceptions.Resources;

/// <summary>Thrown when a requested resource does not exist or is inactive.</summary>
public sealed class ResourceNotFoundException(string message)
    : TorqApplicationException(message, TorqErrorCodes.ResourceNotFound)
{
    public static ResourceNotFoundException ProductBySlug(string slug) =>
        new($"Product with slug '{slug}' was not found.");

    public static ResourceNotFoundException ProductById(Guid id) =>
        new($"Product with id '{id}' was not found.");
}
