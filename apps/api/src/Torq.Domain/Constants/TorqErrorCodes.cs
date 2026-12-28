namespace Torq.Domain.Constants;

/// <summary>Stable machine-readable error codes returned in RFC 7807 Problem Details.</summary>
public static class TorqErrorCodes
{
    public const string ValidationError = "VALIDATION_ERROR";
    public const string Unauthorized = "UNAUTHORIZED";
    public const string RefreshTokenReused = "REFRESH_TOKEN_REUSED";
    public const string Forbidden = "FORBIDDEN";
    public const string ResourceNotFound = "RESOURCE_NOT_FOUND";
    public const string InsufficientStock = "INSUFFICIENT_STOCK";
    public const string ConcurrencyConflict = "CONCURRENCY_CONFLICT";
    public const string EmailAlreadyExists = "EMAIL_ALREADY_EXISTS";
    public const string IdempotencyKeyMissing = "IDEMPOTENCY_KEY_MISSING";
    public const string IdempotencyPayloadMismatch = "IDEMPOTENCY_PAYLOAD_MISMATCH";
    public const string RateLimitExceeded = "RATE_LIMIT_EXCEEDED";
    public const string PaymentGatewayError = "PAYMENT_GATEWAY_ERROR";
    public const string InternalError = "INTERNAL_ERROR";
    public const string ServiceUnavailable = "SERVICE_UNAVAILABLE";
}
