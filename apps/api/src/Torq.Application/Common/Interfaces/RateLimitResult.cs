namespace Torq.Application.Common.Interfaces;

public sealed record RateLimitResult(bool Allowed, int RetryAfterSeconds);
