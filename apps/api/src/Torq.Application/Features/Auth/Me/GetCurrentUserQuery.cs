using MediatR;
using Torq.Application.Common.Interfaces;
using Torq.Domain.Exceptions;

namespace Torq.Application.Features.Auth.Me;

public sealed record GetCurrentUserQuery(Guid UserId) : IRequest<UserProfileDto>;

public sealed class GetCurrentUserQueryHandler(IAuthRepository repository)
    : IRequestHandler<GetCurrentUserQuery, UserProfileDto>
{
    public async Task<UserProfileDto> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        var user = await repository.GetUserByIdAsync(request.UserId, cancellationToken)
            ?? throw new UnauthorizedAccessDomainException("User account not found.");

        return new UserProfileDto(
            user.Id,
            user.Email,
            user.FullName,
            user.Role.ToString().ToLowerInvariant(),
            user.CreatedAt);
    }
}
