using MediatR;
using Torq.Application.Common.Exceptions.Resources;
using Torq.Application.Common.Interfaces;
using Torq.Domain.Entities;
using Torq.Domain.Enums;

namespace Torq.Application.Features.Auth.Register;

/// <summary>Creates a new customer account (ignoring any client-supplied role) and starts a refresh token family.</summary>
public sealed class RegisterCommandHandler(
    IAuthRepository repository,
    IPasswordHasher passwordHasher,
    IAuthTokenService tokenService) : IRequestHandler<RegisterCommand, AuthResultDto>
{
    public async Task<AuthResultDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        if (await repository.EmailExistsAsync(normalizedEmail, cancellationToken))
        {
            throw ConflictException.EmailAlreadyExists(normalizedEmail);
        }

        // Always force Customer role on self-registration (never trust client-supplied role).
        var user = User.Create(
            normalizedEmail,
            passwordHasher.Hash(request.Password),
            request.FullName,
            UserRole.Customer);

        await repository.AddUserAsync(user, cancellationToken);

        var (accessToken, accessExpiresAt) = tokenService.CreateAccessToken(user);
        var rawRefresh = tokenService.GenerateRefreshToken();
        var refreshExpiresAt = DateTimeOffset.UtcNow.AddDays(7);
        var refreshEntity = RefreshToken.Create(
            user.Id,
            Guid.CreateVersion7(),
            tokenService.HashRefreshToken(rawRefresh),
            refreshExpiresAt);

        await repository.AddRefreshTokenAsync(refreshEntity, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);

        return new AuthResultDto(
            accessToken,
            accessExpiresAt,
            rawRefresh,
            refreshExpiresAt,
            new UserProfileDto(user.Id, user.Email, user.FullName, user.Role.ToString().ToLowerInvariant(), user.CreatedAt));
    }
}
