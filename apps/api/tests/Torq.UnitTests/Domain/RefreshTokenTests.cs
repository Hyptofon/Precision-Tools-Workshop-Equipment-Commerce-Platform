using FluentAssertions;
using Torq.Domain.Entities;
using Xunit;

namespace Torq.UnitTests.Domain;

public sealed class RefreshTokenTests
{
    [Fact]
    public void IsExpired_RespectsCurrentTimestamp()
    {
        var now = DateTimeOffset.UtcNow;
        var token = RefreshToken.Create(Guid.NewGuid(), Guid.NewGuid(), "hash-1", now.AddMinutes(5));

        token.IsExpired(now).Should().BeFalse();
        token.IsExpired(now.AddMinutes(5)).Should().BeTrue();
        token.IsExpired(now.AddMinutes(10)).Should().BeTrue();
    }

    [Fact]
    public void Revoke_IsIdempotentAndPreservesFirstReplacementHash()
    {
        var token = RefreshToken.Create(Guid.NewGuid(), Guid.NewGuid(), "hash-1", DateTimeOffset.UtcNow.AddDays(7));

        token.Revoke("hash-2");
        var firstRevokedAt = token.RevokedAt;

        token.Revoke("hash-3");

        token.IsRevoked.Should().BeTrue();
        token.RevokedAt.Should().Be(firstRevokedAt);
        token.ReplacedByTokenHash.Should().Be("hash-2");
    }
}
