using Microsoft.EntityFrameworkCore;
using Torq.Application.Common.Interfaces;
using Torq.Domain.Entities;
using Torq.Infrastructure.Persistence;

namespace Torq.Infrastructure.Auth;

/// <summary>EF Core implementation of <see cref="IAuthRepository"/> backed by PostgreSQL.</summary>
public sealed class AuthRepository(TorqDbContext db) : IAuthRepository
{
    public Task<User?> GetUserByEmailAsync(string normalizedEmail, CancellationToken cancellationToken = default) =>
        db.Users.FirstOrDefaultAsync(u => u.Email == normalizedEmail, cancellationToken);

    public Task<User?> GetUserByIdAsync(Guid userId, CancellationToken cancellationToken = default) =>
        db.Users.FirstOrDefaultAsync(u => u.Id == userId, cancellationToken);

    public Task<bool> EmailExistsAsync(string normalizedEmail, CancellationToken cancellationToken = default) =>
        db.Users.AnyAsync(u => u.Email == normalizedEmail, cancellationToken);

    public async Task AddUserAsync(User user, CancellationToken cancellationToken = default) =>
        await db.Users.AddAsync(user, cancellationToken);

    public Task<RefreshToken?> GetRefreshTokenByHashAsync(string tokenHash, CancellationToken cancellationToken = default) =>
        db.RefreshTokens
            .Include(rt => rt.User)
            .FirstOrDefaultAsync(rt => rt.TokenHash == tokenHash, cancellationToken);

    public async Task AddRefreshTokenAsync(RefreshToken refreshToken, CancellationToken cancellationToken = default) =>
        await db.RefreshTokens.AddAsync(refreshToken, cancellationToken);

    public async Task RevokeTokenFamilyAsync(Guid tokenFamilyId, CancellationToken cancellationToken = default)
    {
        var familyTokens = await db.RefreshTokens
            .Where(rt => rt.TokenFamilyId == tokenFamilyId && rt.RevokedAt == null)
            .ToListAsync(cancellationToken);

        foreach (var token in familyTokens)
        {
            token.Revoke();
        }
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        db.SaveChangesAsync(cancellationToken);
}
