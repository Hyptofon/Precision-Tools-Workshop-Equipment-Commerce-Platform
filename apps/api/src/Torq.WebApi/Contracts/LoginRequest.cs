namespace Torq.WebApi.Contracts;

/// <summary>Request payload for email/password authentication.</summary>
/// <param name="Email">Registered account email address.</param>
/// <param name="Password">Account password.</param>
public sealed record LoginRequest(string Email, string Password);
