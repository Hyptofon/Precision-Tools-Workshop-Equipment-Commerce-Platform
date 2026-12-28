using FluentValidation;
using MediatR;
using Torq.Application.Common.Interfaces;
using Torq.Domain.Entities;
using Torq.Domain.Exceptions;

namespace Torq.Application.Features.Auth.Login;

public sealed record LoginCommand(string Email, string Password) : IRequest<AuthResultDto>;

public sealed class LoginCommandValidator : AbstractValidator<LoginCommand>
{
    public LoginCommandValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress().MaximumLength(255);
        RuleFor(x => x.Password).NotEmpty().MaximumLength(128);
    }
}

public sealed class LoginCommandHandler(
    IAuthRepository repository,
    IPasswordHasher passwordHasher,
    IAuthTokenService tokenService) : IRequestHandler<LoginCommand, AuthResultDto>
{
    public async Task<AuthResultDto> Handle(LoginCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        var user = await repository.GetUserByEmailAsync(normalizedEmail, cancellationToken);

        if (user is null || !user.IsActive || !passwordHasher.Verify(request.Password, user.PasswordHash))
        {
            throw new UnauthorizedAccessDomainException("Invalid email or password.");
        }

        var (accessToken, accessExpiresAt) = tokenService.CreateAccessToken(user);
        var rawRefresh = tokenService.GenerateRefreshToken();
        var refreshExpiresAt = DateTimeOffset.UtcNow.AddDays(7);
        var refreshEntity = RefreshToken.Create(
            user.Id,
            Guid.CreateVersion7(),
            tokenService.HashRefreshToken(rawRefresh),
            refreshExpiresAt);

        await repository.AddRefreshTokenAsync(refreshEntity, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);

        return new AuthResultDto(
            accessToken,
            accessExpiresAt,
            rawRefresh,
            refreshExpiresAt,
            new UserProfileDto(user.Id, user.Email, user.FullName, user.Role.ToString().ToLowerInvariant(), user.CreatedAt));
    }
}
