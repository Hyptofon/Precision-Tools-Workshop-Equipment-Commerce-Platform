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

    public static ResourceNotFoundException CartItemById(Guid id) =>
        new($"Cart item with id '{id}' was not found.");

    public static ResourceNotFoundException OrderById(Guid id) =>
        new($"Order with id '{id}' was not found.");

    public static ResourceNotFoundException CategoryById(Guid id) =>
        new($"Category with id '{id}' was not found.");

    public static ResourceNotFoundException BrandById(Guid id) =>
        new($"Brand with id '{id}' was not found.");
}
