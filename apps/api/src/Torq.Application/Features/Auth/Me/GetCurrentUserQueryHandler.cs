using MediatR;
using Torq.Application.Common.Exceptions.Auth;
using Torq.Application.Common.Interfaces;

namespace Torq.Application.Features.Auth.Me;

/// <summary>Loads the current authenticated user's public profile.</summary>
public sealed class GetCurrentUserQueryHandler(IAuthRepository repository)
    : IRequestHandler<GetCurrentUserQuery, UserProfileDto>
{
    public async Task<UserProfileDto> Handle(GetCurrentUserQuery request, CancellationToken cancellationToken)
    {
        var user = await repository.GetUserByIdAsync(request.UserId, cancellationToken)
            ?? throw UnauthorizedException.UserNotFound();

        return new UserProfileDto(
            user.Id,
            user.Email,
            user.FullName,
            user.Role.ToString().ToLowerInvariant(),
            user.CreatedAt);
    }
}
