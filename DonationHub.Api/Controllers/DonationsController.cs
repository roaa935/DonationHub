using System.Security.Claims;
using Asp.Versioning;
using DonationHub.Application.Features.Donations.GetDonationById;
using DonationHub.Application.Features.Donations.GetMyDonations;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DonationHub.Api.Controllers;

[ApiController]
[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}/donations")]
[Authorize]
public class DonationsController : ControllerBase
{
    private readonly ISender _sender;

    public DonationsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet("mine")]
    public async Task<IActionResult> GetMyDonations(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var userId = GetCurrentUserId();

        if (userId is null)
            return Unauthorized();

        var query = new GetMyDonationsQuery(
            userId.Value,
            Request.Headers.AcceptLanguage.ToString(),
            page,
            pageSize);

        var result = await _sender.Send(query, cancellationToken);

        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetDonationById(
        Guid id,
        CancellationToken cancellationToken)
    {
        var userId = GetCurrentUserId();

        if (userId is null)
            return Unauthorized();

        var query = new GetDonationByIdQuery(
            id,
            userId.Value,
            User.IsInRole("Admin"));

        var result = await _sender.Send(query, cancellationToken);

        if (!result.IsSuccess)
        {
            return StatusCode(
                result.Error.StatusCode,
                result.Error);
        }

        return Ok(result.Value);
    }

    private Guid? GetCurrentUserId()
    {
        var value = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        return Guid.TryParse(value, out var id)
            ? id
            : null;
    }
}