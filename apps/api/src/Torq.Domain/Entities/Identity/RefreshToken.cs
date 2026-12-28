namespace Torq.Domain.Entities;

public sealed class RefreshToken
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public Guid TokenFamilyId { get; private set; }
    public string TokenHash { get; private set; } = string.Empty;
    public DateTimeOffset ExpiresAt { get; private set; }
    public DateTimeOffset? RevokedAt { get; private set; }
    public string? ReplacedByTokenHash { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }

    public User User { get; private set; } = null!;

    private RefreshToken() { }

    public bool IsRevoked => RevokedAt.HasValue;
    public bool IsExpired(DateTimeOffset now) => ExpiresAt <= now;

    public static RefreshToken Create(Guid userId, Guid tokenFamilyId, string tokenHash, DateTimeOffset expiresAt) => new()
    {
        Id = Guid.CreateVersion7(),
        UserId = userId,
        TokenFamilyId = tokenFamilyId,
        TokenHash = tokenHash,
        ExpiresAt = expiresAt,
        CreatedAt = DateTimeOffset.UtcNow
    };

    /// <summary>
    /// Marks the token as revoked idempotently and optionally links the replacement hash for rotation tracing.
    /// </summary>
    public void Revoke(string? replacedByTokenHash = null)
    {
        if (!RevokedAt.HasValue)
        {
            RevokedAt = DateTimeOffset.UtcNow;
            ReplacedByTokenHash = replacedByTokenHash;
        }
    }
}
