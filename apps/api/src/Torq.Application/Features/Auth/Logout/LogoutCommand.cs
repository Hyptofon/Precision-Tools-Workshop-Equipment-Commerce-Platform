using MediatR;

namespace Torq.Application.Features.Auth.Logout;

public sealed record LogoutCommand(string? RawRefreshToken) : IRequest;
