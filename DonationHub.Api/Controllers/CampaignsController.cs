
using Asp.Versioning;
using DonationHub.Application.Common.Results;
using DonationHub.Application.Features.Campaigns;
using DonationHub.Application.Features.Campaigns.CreateCampaign;
using DonationHub.Application.Features.Campaigns.DeleteCampaign;
using DonationHub.Application.Features.Campaigns.GetCampaignById;
using DonationHub.Application.Features.Campaigns.GetCampaigns;
using DonationHub.Application.Features.Campaigns.GetCampaignSuccessStories;
using DonationHub.Application.Features.Campaigns.GetMyCampaigns;
using DonationHub.Application.Features.Campaigns.UpdateCampaign;
using DonationHub.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;

namespace DonationHub.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/auth")]
public class CampaignsController : ControllerBase
{
    private readonly ISender _mediator;

    public CampaignsController(ISender mediator)
    {
        _mediator = mediator;
    }

    // GET: api/v1/campaigns
    // Anonymous
    [HttpGet]
    [AllowAnonymous]
    public async Task<IActionResult> GetAll(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? search = null,
        [FromQuery] Guid? categoryId = null,
        [FromQuery] CampaignStatus? status = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] bool descending = true,
        CancellationToken cancellationToken = default)
    {
        var language = Request.Headers["Accept-Language"].ToString();
        
        var campaigns = await _mediator.Send(
            new GetCampaignsQuery(Language: language,
            Page: page,
            PageSize: pageSize,
            Search: search,
            CategoryId: categoryId,
            Status: status,
            SortBy: sortBy,
            Descending: descending),
            cancellationToken);

        return Ok(campaigns);
    }

    // GET: api/v1/campaigns/success-stories
    // Anonymous
    [HttpGet("success-stories")]
    [AllowAnonymous]
    public async Task<IActionResult> GetSuccessStories(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? search = null,
        [FromQuery] Guid? categoryId = null,
        [FromQuery] CampaignStatus? status = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] bool descending = true,
        CancellationToken cancellationToken = default)
    {
        var language = Request.Headers["Accept-Language"].ToString();

        var campaigns = await _mediator.Send(
            new GetCampaignSuccessStoriesQuery(Language: language,
            Page: page,
            PageSize: pageSize,
            Search: search,
            CategoryId: categoryId,
            Status: status,
            SortBy: sortBy,
            Descending: descending),
            cancellationToken);

        return Ok(campaigns);
    }
    // GET: api/v1/campaigns/mine
    // Campaign Manager only
    [HttpGet("mine")]
    [Authorize(Roles = "CampaignManager")]
    public async Task<IActionResult> GetMyCampaigns(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] string? search = null,
        [FromQuery] Guid? categoryId = null,
        [FromQuery] CampaignStatus? status = null,
        [FromQuery] string? sortBy = null,
        [FromQuery] bool descending = true,
        CancellationToken cancellationToken = default)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userId, out var managerId))
            return Unauthorized();

        var campaigns = await _mediator.Send(
            new GetMyCampaignsQuery(
                ManagerId: managerId,
                Page: page,
                PageSize: pageSize,
                Search: search,
                CategoryId: categoryId,
                Status: status,
                SortBy: sortBy,
                Descending: descending),
            cancellationToken);

        return Ok(campaigns);
    }

    // GET: api/v1/campaigns/{id}
    // Anonymous
    [HttpGet("{id:guid}")]
    [AllowAnonymous]
    public async Task<IActionResult> GetById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var language = Request.Headers["Accept-Language"].ToString();

        var result = await _mediator.Send(
            new GetCampaignByIdQuery(id, language),
            cancellationToken);

        if (!result.IsSuccess)
            return ToProblem(result.Error);

        return Ok(result.Value);
    }

    // POST: api/v1/campaigns
    // Admin only
    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Create(
        [FromBody] CreateCampaignRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userId, out var createdByUserId))
            return Unauthorized();

        var command = new CreateCampaignCommand(
            request.TitleAr,
            request.TitleEn,
            request.DescriptionAr,
            request.DescriptionEn,
            request.GoalAmount,
            request.EndDate,
            request.CategoryId,
            request.BannerFileName,
            createdByUserId);

        var result = await _mediator.Send(
            command,
            cancellationToken);

        if (!result.IsSuccess)
            return ToProblem(result.Error);

        return CreatedAtAction(
            nameof(GetById),
            new { id = result.Value!.Id },
            result.Value);
    }

    // PUT: api/v1/campaigns/{id}
    // Admin only
    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Update(
        Guid id,
        [FromBody] UpdateCampaignRequest request,
        CancellationToken cancellationToken)
    {
        var command = new UpdateCampaignCommand(
            id,
            request.TitleAr,
            request.TitleEn,
            request.DescriptionAr,
            request.DescriptionEn,
            request.GoalAmount,
            request.EndDate,
            request.CategoryId,
            request.BannerFileName,
            request.RowVersion);

        var result = await _mediator.Send(
            command,
            cancellationToken);

        if (!result.IsSuccess)
            return ToProblem(result.Error);

        return Ok(result.Value);
    }

    // DELETE: api/v1/campaigns/{id}
    // Admin only
    [HttpDelete("{id:guid}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(
        Guid id,
        CancellationToken cancellationToken)
    {
        var result = await _mediator.Send(
            new DeleteCampaignCommand(id),
            cancellationToken);

        if (!result.IsSuccess)
            return ToProblem(result.Error);

        return NoContent();
    }

    private IActionResult ToProblem(Error error)
    {
        var details = new ProblemDetails
        {
            Status = error.StatusCode,
            Title = error.Code,
            Detail = error.Message
        };

        details.Extensions["code"] = error.Code;

        return StatusCode(error.StatusCode, details);
    }
}

// HTTP request models

public record CreateCampaignRequest(
    string TitleAr,
    string TitleEn,
    string DescriptionAr,
    string DescriptionEn,
    decimal GoalAmount,
    DateTime EndDate,
    Guid CategoryId,
    string? BannerFileName
);

public record UpdateCampaignRequest(
    string TitleAr,
    string TitleEn,
    string DescriptionAr,
    string DescriptionEn,
    decimal GoalAmount,
    DateTime EndDate,
    Guid CategoryId,
    string? BannerFileName,
    byte[] RowVersion
);
