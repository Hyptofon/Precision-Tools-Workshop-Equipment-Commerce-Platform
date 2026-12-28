namespace Torq.WebApi.Contracts;

/// <summary>Public representation of an authenticated user account.</summary>
public sealed record UserResponse(
    Guid Id,
    string Email,
    string FullName,
    string Role,
    DateTimeOffset CreatedAt);
