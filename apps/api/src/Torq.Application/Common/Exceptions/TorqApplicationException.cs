namespace Torq.Application.Common.Exceptions;

public abstract class TorqApplicationException(string message, string errorCode) : Exception(message)
{
    public string ErrorCode { get; } = errorCode;
}
