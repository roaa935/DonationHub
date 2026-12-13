
using Asp.Versioning;
using DonationHub.Application.Features.Authentication;
using DonationHub.Application.Features.Authentication.CreateStaff;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace DonationHub.Api.Controllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/auth")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly ISender _sender;

    public AdminController(ISender sender)
    {
        _sender = sender;
    }

    [HttpPost("staff")]
    public async Task<IActionResult> CreateStaff(
        CreateStaffRequest request,
        CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new CreateStaffCommand(request), cancellationToken);

        if (!result.IsSuccess)
        {
            return StatusCode(
                result.Error.StatusCode,
                new
                {
                    code = result.Error.Code,
                    message = result.Error.Message
                });
        }

        return Ok(result.Value);
    }
}
