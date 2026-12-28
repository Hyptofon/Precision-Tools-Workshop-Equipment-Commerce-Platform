using MediatR;
using Torq.Application.Common.Interfaces;

namespace Torq.Application.Features.Auth.Logout;

public sealed record LogoutCommand(string? RawRefreshToken) : IRequest;

public sealed class LogoutCommandHandler(
    IAuthRepository repository,
    IAuthTokenService tokenService) : IRequestHandler<LogoutCommand>
{
    public async Task Handle(LogoutCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.RawRefreshToken))
        {
            return;
        }

        var hash = tokenService.HashRefreshToken(request.RawRefreshToken);
        var existing = await repository.GetRefreshTokenByHashAsync(hash, cancellationToken);
        if (existing is not null && !existing.IsRevoked)
        {
            existing.Revoke();
            await repository.SaveChangesAsync(cancellationToken);
        }
    }
}
