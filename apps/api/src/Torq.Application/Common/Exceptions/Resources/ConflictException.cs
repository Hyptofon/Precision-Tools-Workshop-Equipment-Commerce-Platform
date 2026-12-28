using Torq.Domain.Constants;

namespace Torq.Application.Common.Exceptions.Resources;

/// <summary>Thrown on resource uniqueness or optimistic concurrency conflicts.</summary>
public sealed class ConflictException(string message, string errorCode = TorqErrorCodes.ConcurrencyConflict)
    : TorqApplicationException(message, errorCode)
{
    public static ConflictException EmailAlreadyExists(string email) =>
        new($"An account with email '{email}' already exists.", TorqErrorCodes.EmailAlreadyExists);

    public static ConflictException ProductSkuExists(string sku) =>
        new($"A product with SKU '{sku}' already exists.", TorqErrorCodes.ConcurrencyConflict);

    public static ConflictException ProductSlugExists(string slug) =>
        new($"A product with slug '{slug}' already exists.", TorqErrorCodes.ConcurrencyConflict);

    public static ConflictException ProductVersionConflict(Guid id, long expectedVersion, long currentVersion) =>
        new(
            $"Product '{id}' version conflict: expected {expectedVersion}, current is {currentVersion}. Reload and retry.",
            TorqErrorCodes.ConcurrencyConflict);
}
