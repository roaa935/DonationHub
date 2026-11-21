using DonationHub.Domain.Entities;
using DonationHub.Domain.Enums;
using DonationHub.Domain.ValueObjects;
using FluentAssertions;

namespace DonationHub.UnitTests.Domain;

public class CampaignTests
{
    private static readonly DateTime Now =
        new(2026, 11, 21, 12, 0, 0, DateTimeKind.Utc);

    private static readonly Guid CategoryId = Guid.NewGuid();
    private static readonly Guid UserId = Guid.NewGuid();

    private static Campaign CreateCampaign(
        decimal goal = 1000,
        DateTime? endDate = null)
    {
        return Campaign.Create(
            titleAr: "عنوان الحملة",
            titleEn: "Campaign Title",
            descriptionAr: "وصف الحملة",
            descriptionEn: "Campaign description",
            goalAmount: Money.Create(goal, "USD"),
            endDate: endDate ?? Now.AddDays(10),
            categoryId: CategoryId,
            bannerFileName: null,
            createdByUserId: UserId,
            nowUtc: Now);
    }

    // Test 1
    [Fact]
    public void Create_ZeroGoal_ThrowsArgumentException()
    {
        // Arrange
        var goal = Money.Create(0, "USD");

        // Act
        var act = () => Campaign.Create(
            "عنوان الحملة",
            "Campaign Title",
            "وصف الحملة",
            "Campaign description",
            goal,
            Now.AddDays(10),
            CategoryId,
            null,
            UserId,
            Now);

        // Assert
        act.Should()
            .Throw<ArgumentException>()
            .WithMessage("*Goal amount must be positive*");
    }

    // Test 2
    [Fact]
    public void Create_EndDateInPast_ThrowsArgumentException()
    {
        // Arrange
        var pastDate = Now.AddDays(-1);

        // Act
        var act = () => CreateCampaign(endDate: pastDate);

        // Assert
        act.Should()
            .Throw<ArgumentException>()
            .WithMessage("*End date must be in the future*");
    }

    // Test 3
    [Fact]
    public void UpdateGoalAmount_BelowRaisedAmount_ThrowsInvalidOperationException()
    {
        // Arrange
        var campaign = CreateCampaign(goal: 1000);

        campaign.RecordSuccessfulDonation(
            Money.Create(500, "USD"),
            Now.AddMinutes(1));

        var newGoal = Money.Create(400, "USD");

        // Act
        var act = () => campaign.UpdateGoalAmount(
            newGoal,
            Now.AddMinutes(2));

        // Assert
        act.Should()
            .Throw<InvalidOperationException>()
            .WithMessage("*Goal cannot be lower than the raised amount*");
    }

    // Test 4
    [Fact]
    public void Update_CompletedCampaign_ThrowsInvalidOperationException()
    {
        // Arrange
        var campaign = CreateCampaign();

        campaign.MarkCompleted(Now.AddMinutes(1));

        // Act
        var act = () => campaign.Update(
            "عنوان جديد",
            "New title",
            "وصف جديد",
            "New description",
            Money.Create(2000, "USD"),
            Now.AddDays(20),
            CategoryId,
            null,
            Now.AddMinutes(2));

        // Assert
        act.Should()
            .Throw<InvalidOperationException>()
            .WithMessage("*Final campaign status cannot be changed*");
    }

    // Test 7
    [Fact]
    public void RecordSuccessfulDonation_ReachesGoal_MarksCampaignCompleted()
    {
        // Arrange
        var campaign = CreateCampaign(goal: 1000);

        // Act
        campaign.RecordSuccessfulDonation(
            Money.Create(1000, "USD"),
            Now.AddMinutes(1));

        // Assert
        campaign.Status.Should().Be(CampaignStatus.Completed);
        campaign.RaisedAmount.Amount.Should().Be(1000);
    }
}