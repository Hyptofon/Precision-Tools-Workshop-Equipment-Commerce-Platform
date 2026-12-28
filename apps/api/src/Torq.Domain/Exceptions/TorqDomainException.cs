namespace Torq.Domain.Exceptions;

public abstract class TorqDomainException(string message, string errorCode) : Exception(message)
{
    public string ErrorCode { get; } = errorCode;
}
