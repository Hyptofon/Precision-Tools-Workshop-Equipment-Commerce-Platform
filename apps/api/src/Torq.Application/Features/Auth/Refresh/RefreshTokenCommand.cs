using MediatR;
using Torq.Application.Common.Interfaces;
using Torq.Domain.Entities;
using Torq.Domain.Exceptions;

namespace Torq.Application.Features.Auth.Refresh;

public sealed record RefreshTokenCommand(string? RawRefreshToken) : IRequest<AuthResultDto>;

public sealed class RefreshTokenCommandHandler(
    IAuthRepository repository,
    IAuthTokenService tokenService) : IRequestHandler<RefreshTokenCommand, AuthResultDto>
{
    public async Task<AuthResultDto> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.RawRefreshToken))
        {
            throw new UnauthorizedAccessDomainException("Refresh token is missing.");
        }

        var incomingHash = tokenService.HashRefreshToken(request.RawRefreshToken);
        var existing = await repository.GetRefreshTokenByHashAsync(incomingHash, cancellationToken);
        if (existing is null)
        {
            throw new UnauthorizedAccessDomainException("Refresh token is invalid.");
        }

        // Reuse detection: presenting a previously revoked token compromises the whole family.
        if (existing.IsRevoked)
        {
            await repository.RevokeTokenFamilyAsync(existing.TokenFamilyId, cancellationToken);
            await repository.SaveChangesAsync(cancellationToken);
            throw new UnauthorizedAccessDomainException("Refresh token reuse detected. Session revoked.");
        }

        if (existing.IsExpired(DateTimeOffset.UtcNow) || !existing.User.IsActive)
        {
            existing.Revoke();
            await repository.SaveChangesAsync(cancellationToken);
            throw new UnauthorizedAccessDomainException("Refresh token has expired.");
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
