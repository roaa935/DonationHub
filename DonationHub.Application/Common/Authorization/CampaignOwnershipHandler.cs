using System.Security.Claims;
using DonationHub.Domain.Entities;
using Microsoft.AspNetCore.Authorization;

namespace DonationHub.Application.Common.Authorization;

public class CampaignOwnershipHandler
    : AuthorizationHandler<CampaignOwnershipRequirement, Campaign>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        CampaignOwnershipRequirement requirement,
        Campaign campaign)
    {
        if (context.User.IsInRole("Admin"))
        {
            context.Succeed(requirement);
            return Task.CompletedTask;
        }

        var userId = context.User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (Guid.TryParse(userId, out var currentUserId) &&
            campaign.CreatedByUserId == currentUserId)
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}