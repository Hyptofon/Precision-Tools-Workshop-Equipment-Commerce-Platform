using Torq.Domain.Constants;

namespace Torq.Domain.Exceptions;

/// <summary>Raised when a requested deduction would reduce product stock below zero.</summary>
public sealed class InsufficientStockException(string message)
    : TorqDomainException(message, TorqErrorCodes.InsufficientStock);
