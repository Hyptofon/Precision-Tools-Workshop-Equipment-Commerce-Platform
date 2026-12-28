using MediatR;

namespace Torq.Application.Features.Auth.Login;

public sealed record LoginCommand(string Email, string Password) : IRequest<AuthResultDto>;
