using System.Reflection;
using FluentAssertions;
using NSubstitute;
using Torq.Application.Common.Exceptions.Auth;
using Torq.Application.Common.Interfaces;
using Torq.Application.Features.Auth.Refresh;
using Torq.Domain.Constants;
using Torq.Domain.Entities;
using Torq.Domain.Enums;
using Xunit;

namespace Torq.UnitTests.Application;

public sealed class RefreshTokenCommandHandlerTests
{
    private readonly IAuthRepository _repository = Substitute.For<IAuthRepository>();
    private readonly IAuthTokenService _tokenService = Substitute.For<IAuthTokenService>();
    private readonly RefreshTokenCommandHandler _handler;

    public RefreshTokenCommandHandlerTests()
    {
        _handler = new RefreshTokenCommandHandler(_repository, _tokenService);
    }

    [Fact]
    public async Task Handle_MissingToken_ThrowsUnauthorizedException()
    {
        var act = () => _handler.Handle(new RefreshTokenCommand(null), CancellationToken.None);

        await act.Should().ThrowAsync<UnauthorizedException>();
    }

    [Fact]
    public async Task Handle_RevokedTokenReuse_RevokesEntireFamilyAndThrowsReuseError()
    {
        var familyId = Guid.NewGuid();
        var token = RefreshToken.Create(Guid.NewGuid(), familyId, "spent-hash", DateTimeOffset.UtcNow.AddDays(5));
        token.Revoke("next-hash");

        _tokenService.HashRefreshToken("spent-raw").Returns("spent-hash");
        _repository.GetRefreshTokenByHashAsync("spent-hash", Arg.Any<CancellationToken>()).Returns(token);

        var act = () => _handler.Handle(new RefreshTokenCommand("spent-raw"), CancellationToken.None);

        var ex = await act.Should().ThrowAsync<UnauthorizedException>();
        ex.Which.ErrorCode.Should().Be(TorqErrorCodes.RefreshTokenReused);
        await _repository.Received(1).RevokeTokenFamilyAsync(familyId, Arg.Any<CancellationToken>());
        await _repository.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Handle_ValidActiveToken_RotatesAndReturnsNewPair()
    {
        var user = User.Create("qa@torq.dev", "hashed-pw", "QA User", UserRole.Customer);
        var familyId = Guid.NewGuid();
        var existing = RefreshToken.Create(user.Id, familyId, "old-hash", DateTimeOffset.UtcNow.AddDays(5));
        AttachUser(existing, user);

        _tokenService.HashRefreshToken("old-raw").Returns("old-hash");
        _tokenService.GenerateRefreshToken().Returns("new-raw");
        _tokenService.HashRefreshToken("new-raw").Returns("new-hash");
        _tokenService.CreateAccessToken(user).Returns(("jwt-new", DateTimeOffset.UtcNow.AddMinutes(15)));
        _repository.GetRefreshTokenByHashAsync("old-hash", Arg.Any<CancellationToken>()).Returns(existing);

        var result = await _handler.Handle(new RefreshTokenCommand("old-raw"), CancellationToken.None);

        result.AccessToken.Should().Be("jwt-new");
        result.RefreshToken.Should().Be("new-raw");
        existing.IsRevoked.Should().BeTrue();
        existing.ReplacedByTokenHash.Should().Be("new-hash");
        await _repository.Received(1).AddRefreshTokenAsync(
            Arg.Is<RefreshToken>(t => t.TokenFamilyId == familyId && t.TokenHash == "new-hash"),
            Arg.Any<CancellationToken>());
        await _repository.Received(1).SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    private static void AttachUser(RefreshToken token, User user)
    {
        typeof(RefreshToken)
            .GetProperty(nameof(RefreshToken.User), BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)!
            .SetValue(token, user);
    }
}
