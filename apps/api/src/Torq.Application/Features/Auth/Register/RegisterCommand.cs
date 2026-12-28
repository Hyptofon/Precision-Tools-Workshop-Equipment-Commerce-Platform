using MediatR;

namespace Torq.Application.Features.Auth.Register;

public sealed record RegisterCommand(string Email, string Password, string FullName) : IRequest<AuthResultDto>;
