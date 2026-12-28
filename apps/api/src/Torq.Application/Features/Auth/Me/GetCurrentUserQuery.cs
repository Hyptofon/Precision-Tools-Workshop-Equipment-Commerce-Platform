using MediatR;

namespace Torq.Application.Features.Auth.Me;

public sealed record GetCurrentUserQuery(Guid UserId) : IRequest<UserProfileDto>;
