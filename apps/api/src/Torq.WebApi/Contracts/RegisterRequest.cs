namespace Torq.WebApi.Contracts;

/// <summary>Request payload for self-registration. Client-supplied roles are ignored.</summary>
/// <param name="Email">Valid email address with a domain TLD (max 255 chars).</param>
/// <param name="Password">8–128 chars with uppercase, lowercase, digit, and special character.</param>
/// <param name="FullName">Customer full name (2–150 non-space chars).</param>
public sealed record RegisterRequest(string Email, string Password, string FullName);
