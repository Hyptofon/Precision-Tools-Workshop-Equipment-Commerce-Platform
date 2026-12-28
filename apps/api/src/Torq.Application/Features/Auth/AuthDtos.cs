namespace Torq.Application.Features.Auth;

public sealed record UserProfileDto(
    Guid Id,
    string Email,
    string FullName,
    string Role,
    DateTimeOffset CreatedAt);

public sealed record AuthResultDto(
    string AccessToken,
    DateTimeOffset AccessTokenExpiresAt,
    string RefreshToken,
    DateTimeOffset RefreshTokenExpiresAt,
    UserProfileDto User);
