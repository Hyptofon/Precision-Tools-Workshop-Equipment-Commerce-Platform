using Torq.Application.Features.Auth;

namespace Torq.WebApi.Contracts;

public static class AuthMappings
{
    public static AuthResponse ToResponse(this AuthResultDto dto) =>
        new(dto.AccessToken, dto.AccessTokenExpiresAt, dto.User.ToResponse());

    public static UserResponse ToResponse(this UserProfileDto dto) =>
        new(dto.Id, dto.Email, dto.FullName, dto.Role, dto.CreatedAt);
}
