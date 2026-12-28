namespace Torq.Domain.Exceptions;

/// <summary>Base exception for pure domain invariant violations (no HTTP status coupling).</summary>
public abstract class TorqDomainException(string message, string errorCode) : Exception(message)
{
    public string ErrorCode { get; } = errorCode;
}
