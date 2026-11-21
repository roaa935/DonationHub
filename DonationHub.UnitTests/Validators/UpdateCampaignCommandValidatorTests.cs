using DonationHub.Application.Features.Campaigns.UpdateCampaign;
using FluentAssertions;

namespace DonationHub.UnitTests.Validators;

public class UpdateCampaignCommandValidatorTests
{
    private readonly UpdateCampaignCommandValidator _validator = new();

    private static UpdateCampaignCommand CreateValidCommand() =>
        new(
            Guid.NewGuid(),
            "عنوان الحملة",
            "Campaign Title",
            "وصف الحملة",
            "Campaign description",
            1000,
            DateTime.UtcNow.AddDays(10),
            Guid.NewGuid(),
            null,
            [1, 2, 3]);

    [Fact]
    public void Validate_ValidCommand_ShouldPass()
    {
        // Arrange
        var command = CreateValidCommand();

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Validate_EmptyId_ShouldFail()
    {
        // Arrange
        var command = CreateValidCommand() with
        {
            Id = Guid.Empty
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(
            error => error.PropertyName == nameof(command.Id));
    }

    [Fact]
    public void Validate_EmptyRowVersion_ShouldFail()
    {
        // Arrange
        var command = CreateValidCommand() with
        {
            RowVersion = []
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(
            error => error.PropertyName == nameof(command.RowVersion));
    }

    [Fact]
    public void Validate_NonPositiveGoalAmount_ShouldFail()
    {
        // Arrange
        var command = CreateValidCommand() with
        {
            GoalAmount = -100
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(
            error => error.PropertyName == nameof(command.GoalAmount));
    }
}