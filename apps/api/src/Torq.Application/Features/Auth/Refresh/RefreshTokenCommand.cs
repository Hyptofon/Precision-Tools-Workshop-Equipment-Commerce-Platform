using MediatR;

namespace Torq.Application.Features.Auth.Refresh;

public sealed record RefreshTokenCommand(string? RawRefreshToken) : IRequest<AuthResultDto>;
