using FluentAssertions;
using Torq.Application.Features.Admin.UpdateOrderStatus;
using Xunit;

namespace Torq.UnitTests.Application;

public sealed class UpdateOrderStatusCommandValidatorTests
{
    private readonly UpdateOrderStatusCommandValidator _validator = new();

    [Theory]
    [InlineData("paid")]
    [InlineData("processing")]
    [InlineData("shipped")]
    [InlineData("delivered")]
    [InlineData("cancelled")]
    public void Validate_KnownStatuses_Passes(string status)
    {
        var cmd = new UpdateOrderStatusCommand(Guid.NewGuid(), "trace-1", Guid.NewGuid(), status);

        _validator.Validate(cmd).IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_UnknownStatus_Fails()
    {
        var cmd = new UpdateOrderStatusCommand(Guid.NewGuid(), "trace-1", Guid.NewGuid(), "refunded");

        _validator.Validate(cmd).Errors.Should().Contain(e => e.PropertyName == nameof(UpdateOrderStatusCommand.Status));
    }
}
