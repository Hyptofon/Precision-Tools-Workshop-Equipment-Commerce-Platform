using FluentAssertions;
using Torq.Application.Features.Auth.Register;
using Xunit;

namespace Torq.UnitTests.Application;

public sealed class RegisterCommandValidatorTests
{
    private readonly RegisterCommandValidator _validator = new();

    [Fact]
    public void Validate_ValidCommand_Passes()
    {
        var cmd = new RegisterCommand("qa@torq.dev", "StrongP@ss1", "Taras Shevchenko");

        _validator.Validate(cmd).IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("not-an-email")]
    [InlineData("user@localhost")]
    [InlineData("")]
    public void Validate_InvalidEmail_Fails(string email)
    {
        var cmd = new RegisterCommand(email, "StrongP@ss1", "Taras Shevchenko");

        _validator.Validate(cmd).Errors.Should().Contain(e => e.PropertyName == nameof(RegisterCommand.Email));
    }

    [Theory]
    [InlineData("short1!")]
    [InlineData("alllowercase1!")]
    [InlineData("ALLUPPERCASE1!")]
    [InlineData("NoDigitsHere!")]
    [InlineData("NoSpecialChar1")]
    public void Validate_WeakPassword_Fails(string password)
    {
        var cmd = new RegisterCommand("qa@torq.dev", password, "Taras Shevchenko");

        _validator.Validate(cmd).Errors.Should().Contain(e => e.PropertyName == nameof(RegisterCommand.Password));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("A")]
    public void Validate_TooShortFullName_Fails(string fullName)
    {
        var cmd = new RegisterCommand("qa@torq.dev", "StrongP@ss1", fullName);

        _validator.Validate(cmd).Errors.Should().Contain(e => e.PropertyName == nameof(RegisterCommand.FullName));
    }
}
