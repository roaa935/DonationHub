using Asp.Versioning;
using DonationHub.Application.Features.Donations.GetAllDonations;
using DonationHub.Application.Features.Donations.MarkDonationSucceeded;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using DonationHub.Domain.Enums;

namespace DonationHub.Api.Controllers;

[ApiController]
[ApiVersion(1.0)]
[Route("api/v{version:apiVersion}/admin/donations")]
[Authorize(Roles = "Admin")]
public class AdminDonationsController : ControllerBase
{
    private readonly ISender _sender;

    public AdminDonationsController(ISender sender)
    {
        _sender = sender;
    }

    [HttpGet]
    public async Task<IActionResult> GetAllDonations(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] DonationStatus? status = null,
        [FromQuery] Guid? campaignId = null,
        [FromQuery] Guid? donorId = null,
        [FromQuery] DateTime? from = null,
        [FromQuery] DateTime? to = null,
        CancellationToken cancellationToken = default)
    {
        var query = new GetAllDonationsQuery(
            page,
            pageSize,
            status,
            campaignId,
            donorId,
            from,
            to);

        var result = await _sender.Send(query, cancellationToken);

        return Ok(result);
    }

    [HttpPost("{id:guid}/mark-succeeded")]
    public async Task<IActionResult> MarkSucceeded(
        Guid id,
        CancellationToken cancellationToken)
    {
        var command = new MarkDonationSucceededCommand(id);

        var result = await _sender.Send(
            command,
            cancellationToken);

        if (!result.IsSuccess)
        {
            return StatusCode(
                result.Error.StatusCode,
                result.Error);
        }

        return Ok(result.Value);
    }
}