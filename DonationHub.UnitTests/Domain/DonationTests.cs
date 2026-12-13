
using DonationHub.Domain.Entities;
using DonationHub.Domain.Enums;
using DonationHub.Domain.ValueObjects;
using FluentAssertions;

namespace DonationHub.UnitTests.Domain;

public class DonationTests
{
    private static readonly DateTime Now =
        new(2026, 12, 13, 10, 0, 0, DateTimeKind.Utc);

    private static readonly Guid CampaignId = Guid.NewGuid();
    private static readonly Guid DonorId = Guid.NewGuid();

    [Theory]
    [InlineData(1)]
    [InlineData(100)]
    [InlineData(10000)]
    public void Create_WithValidAmount_ShouldCreatePendingDonation(
        decimal amount)
    {
        // Arrange
        var money = Money.Create(amount, "EGP");

        // Act
        var donation = Donation.Create(
            CampaignId,
            DonorId,
            money,
            minAmount: 1,
            maxAmount: 10000,
            nowUtc: Now);

        // Assert
        donation.Should().NotBeNull();
        donation.Status.Should().Be(DonationStatus.Pending);
        donation.CampaignId.Should().Be(CampaignId);
        donation.DonorUserId.Should().Be(DonorId);
        donation.Amount.Amount.Should().Be(amount);
        donation.CompletedAt.Should().BeNull();
        donation.ReceiptNumber.Should().BeNull();
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(10001)]
    public void Create_WithAmountOutsideLimits_ShouldThrow(
        decimal amount)
    {
        // Arrange
        var money = Money.Create(amount, "EGP");

        // Act
        var act = () => Donation.Create(
            CampaignId,
            DonorId,
            money,
            minAmount: 1,
            maxAmount: 10000,
            nowUtc: Now);

        // Assert
        act.Should().Throw<ArgumentException>();
    }

    [Fact]
    public void MarkSucceeded_WhenPending_ShouldSetFinalDetails()
    {
        // Arrange
        var donation = CreateValidDonation();
        const string receipt = "DN-2026-000001";

        // Act
        donation.MarkSucceeded(Now, receipt);

        // Assert
        donation.Status.Should().Be(DonationStatus.Succeeded);
        donation.CompletedAt.Should().Be(Now);
        donation.ReceiptNumber.Should().Be(receipt);
    }

    [Fact]
    public void MarkSucceeded_WhenAlreadySucceeded_ShouldThrow()
    {
        // Arrange
        var donation = CreateValidDonation();
        donation.MarkSucceeded(Now, "DN-2026-000001");

        // Act
        var act = () => donation.MarkSucceeded(
            Now.AddMinutes(1), "DN-2026-000002");

        // Assert
        act.Should().Throw<InvalidOperationException>();
    }

    [Fact]
    public void MarkFailed_WhenAlreadySucceeded_ShouldThrow()
    {
        // Arrange
        var donation = CreateValidDonation();
        donation.MarkSucceeded(Now, "DN-2026-000001");

        // Act
        var act = () => donation.MarkFailed(
            "Payment failed", Now.AddMinutes(1));

        // Assert
        act.Should().Throw<InvalidOperationException>();
    }

    private static Donation CreateValidDonation()
    {
        return Donation.Create(
            CampaignId,
            DonorId,
            Money.Create(100, "EGP"),
            minAmount: 1,
            maxAmount: 10000,
            nowUtc: Now);
    }
}
