using Torq.Domain.Constants;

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

public sealed class DomainRuleException(string message, string errorCode = TorqErrorCodes.ValidationError)
    : TorqDomainException(message, errorCode, 400);

public sealed class ResourceNotFoundException(string message)
    : TorqDomainException(message, TorqErrorCodes.ResourceNotFound, 404);

public sealed class ForbiddenAccessException(string message = "Access to this resource is forbidden.")
    : TorqDomainException(message, TorqErrorCodes.Forbidden, 403);

public sealed class UnauthorizedAccessDomainException(string message = "Authentication is required.")
    : TorqDomainException(message, TorqErrorCodes.Unauthorized, 401);

public sealed class InsufficientStockException(string message)
    : TorqDomainException(message, TorqErrorCodes.InsufficientStock, 409);

public sealed class ConflictException(string message, string errorCode = TorqErrorCodes.ConcurrencyConflict)
    : TorqDomainException(message, errorCode, 409);

public sealed class UnprocessableEntityException(string message, string errorCode)
    : TorqDomainException(message, errorCode, 422);

public sealed class PaymentGatewayException(string message)
    : TorqDomainException(message, TorqErrorCodes.PaymentGatewayError, 502);
