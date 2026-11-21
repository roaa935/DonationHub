using DonationHub.Application.Features.Campaigns.CreateCampaign;
using FluentAssertions;

namespace DonationHub.UnitTests.Validators;

public class CreateCampaignCommandValidatorTests
{
    private readonly CreateCampaignCommandValidator _validator = new();

    private static CreateCampaignCommand CreateValidCommand() =>
        new(
            "عنوان الحملة",
            "Campaign Title",
            "وصف الحملة",
            "Campaign description",
            1000,
            DateTime.UtcNow.AddDays(10),
            Guid.NewGuid(),
            null,
            Guid.NewGuid());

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
    public void Validate_EmptyCategoryId_ShouldFail()
    {
        // Arrange
        var command = CreateValidCommand() with
        {
            CategoryId = Guid.Empty
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(
            error => error.PropertyName == nameof(command.CategoryId));
    }

    [Fact]
    public void Validate_NonPositiveGoalAmount_ShouldFail()
    {
        // Arrange
        var command = CreateValidCommand() with
        {
            GoalAmount = 0
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(
            error => error.PropertyName == nameof(command.GoalAmount));
    }

    [Fact]
    public void Validate_EmptyTitle_ShouldFail()
    {
        // Arrange
        var command = CreateValidCommand() with
        {
            TitleEn = ""
        };

        // Act
        var result = _validator.Validate(command);

        // Assert
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(
            error => error.PropertyName == nameof(command.TitleEn));
    }
}