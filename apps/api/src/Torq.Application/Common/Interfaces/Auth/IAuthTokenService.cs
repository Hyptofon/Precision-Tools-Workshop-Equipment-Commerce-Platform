using Torq.Domain.Entities;

namespace Torq.Application.Common.Interfaces;

/// <summary>Issues signed JWT access tokens and cryptographically random opaque refresh tokens.</summary>
public interface IAuthTokenService
{
    (string AccessToken, DateTimeOffset ExpiresAt) CreateAccessToken(User user);
    string GenerateRefreshToken();
    string HashRefreshToken(string rawToken);
}
