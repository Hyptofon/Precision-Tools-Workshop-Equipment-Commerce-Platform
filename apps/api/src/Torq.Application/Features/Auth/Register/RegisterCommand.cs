using FluentValidation;
using MediatR;
using Torq.Application.Common.Interfaces;
using Torq.Domain.Constants;
using Torq.Domain.Entities;
using Torq.Domain.Enums;
using Torq.Domain.Exceptions;

namespace Torq.Application.Features.Auth.Register;

public sealed record RegisterCommand(string Email, string Password, string FullName) : IRequest<AuthResultDto>;

public sealed class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty()
            .MaximumLength(255)
            .EmailAddress()
            .Matches(@"^[^@\s]+@[^@\s]+\.[a-zA-Z]{2,}$")
            .WithMessage("Email must include a valid domain (e.g., user@example.com).");

        RuleFor(x => x.Password)
            .NotEmpty()
            .MinimumLength(8)
            .MaximumLength(128)
            .Matches("[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
            .Matches("[a-z]").WithMessage("Password must contain at least one lowercase letter.")
            .Matches("[0-9]").WithMessage("Password must contain at least one digit.")
            .Matches("[^a-zA-Z0-9]").WithMessage("Password must contain at least one special character.");

        RuleFor(x => x.FullName)
            .NotEmpty()
            .Must(name => !string.IsNullOrWhiteSpace(name) && name.Trim().Length >= 2)
            .WithMessage("Full name must contain at least 2 non-space characters.")
            .MaximumLength(150);
    }
}

public sealed class RegisterCommandHandler(
    IAuthRepository repository,
    IPasswordHasher passwordHasher,
    IAuthTokenService tokenService) : IRequestHandler<RegisterCommand, AuthResultDto>
{
    public async Task<AuthResultDto> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var normalizedEmail = request.Email.Trim().ToLowerInvariant();
        if (await repository.EmailExistsAsync(normalizedEmail, cancellationToken))
        {
            throw new ConflictException(
                $"An account with email '{normalizedEmail}' already exists.",
                TorqErrorCodes.EmailAlreadyExists);
        }

        // Always force Customer role on self-registration (never trust client-supplied role).
        var user = User.Create(
            normalizedEmail,
            passwordHasher.Hash(request.Password),
            request.FullName,
            UserRole.Customer);

        await repository.AddUserAsync(user, cancellationToken);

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
