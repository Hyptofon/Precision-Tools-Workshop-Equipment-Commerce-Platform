namespace Torq.Domain.Exceptions;

public abstract class TorqDomainException : Exception
{
    public string ErrorCode { get; }
    public int HttpStatusCode { get; }

    protected TorqDomainException(string message, string errorCode, int httpStatusCode)
        : base(message)
    {
        ErrorCode = errorCode;
        HttpStatusCode = httpStatusCode;
    }
}
