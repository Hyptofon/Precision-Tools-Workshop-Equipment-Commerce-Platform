using MediatR;
using Torq.Application.Common.Exceptions.Auth;
using Torq.Application.Common.Interfaces;
using Torq.Domain.Entities;

namespace Torq.Application.Features.Auth.Refresh;

/// <summary>Rotates refresh tokens and revokes the entire token family if a spent token is replayed.</summary>
public sealed class RefreshTokenCommandHandler(
    IAuthRepository repository,
    IAuthTokenService tokenService) : IRequestHandler<RefreshTokenCommand, AuthResultDto>
{
    public async Task<AuthResultDto> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.RawRefreshToken))
        {
            throw UnauthorizedException.RefreshTokenMissing();
        }

        var incomingHash = tokenService.HashRefreshToken(request.RawRefreshToken);
        var existing = await repository.GetRefreshTokenByHashAsync(incomingHash, cancellationToken);
        if (existing is null)
        {
            throw UnauthorizedException.RefreshTokenInvalid();
        }

        // Reuse detection: presenting a previously revoked token compromises the whole family.
        if (existing.IsRevoked)
        {
            await repository.RevokeTokenFamilyAsync(existing.TokenFamilyId, cancellationToken);
            await repository.SaveChangesAsync(cancellationToken);
            throw UnauthorizedException.RefreshTokenReuseDetected();
        }

        if (existing.IsExpired(DateTimeOffset.UtcNow) || !existing.User.IsActive)
        {
            existing.Revoke();
            await repository.SaveChangesAsync(cancellationToken);
            throw UnauthorizedException.RefreshTokenExpired();
        }

        var rawNewRefresh = tokenService.GenerateRefreshToken();
        var newHash = tokenService.HashRefreshToken(rawNewRefresh);
        var newExpiresAt = DateTimeOffset.UtcNow.AddDays(7);

        existing.Revoke(newHash);
        var replacement = RefreshToken.Create(existing.UserId, existing.TokenFamilyId, newHash, newExpiresAt);
        await repository.AddRefreshTokenAsync(replacement, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);

        var user = existing.User;
        var (accessToken, accessExpiresAt) = tokenService.CreateAccessToken(user);

        return new AuthResultDto(
            accessToken,
            accessExpiresAt,
            rawNewRefresh,
            newExpiresAt,
            new UserProfileDto(user.Id, user.Email, user.FullName, user.Role.ToString().ToLowerInvariant(), user.CreatedAt));
    }
}
