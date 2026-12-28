using Torq.Domain.Constants;

namespace Torq.Domain.Exceptions;

public sealed class InsufficientStockException(string message)
    : TorqDomainException(message, TorqErrorCodes.InsufficientStock, 409);
