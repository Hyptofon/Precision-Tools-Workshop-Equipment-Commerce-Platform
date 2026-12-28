namespace Torq.Application.Common.Exceptions;

/// <summary>Base exception for application use-case, authorization, and external-adapter failures (mapped to HTTP in WebApi).</summary>
public abstract class TorqApplicationException(string message, string errorCode) : Exception(message)
{
    public string ErrorCode { get; } = errorCode;
}
