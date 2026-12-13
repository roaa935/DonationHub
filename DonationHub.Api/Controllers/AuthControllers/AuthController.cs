
using Asp.Versioning;
using DonationHub.Application.Features.Authentication.GetCurrentUser;
using DonationHub.Application.Features.Authentication.Login;
using DonationHub.Application.Features.Authentication.Logout;
using DonationHub.Application.Features.Authentication.Register;
using DonationHub.Application.Features.Authentication.TokenRefresh;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using System.Security.Claims;

namespace DonationHub.Api.Controllers.AuthControllers;

[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/auth")]
[EnableRateLimiting("auth")]
public class AuthController : ControllerBase
{
    private readonly ISender _sender;

    public AuthController(ISender sender)
    {
        _sender = sender;
    }

    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request , CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new RegisterCommand(request), cancellationToken);
        return ToActionResult(result);
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new LoginCommand(request), cancellationToken);
        return ToActionResult(result);
    }

    [Authorize]
    [HttpGet("me")]
    public async Task<IActionResult> Me(CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue("UserId");

        if (!Guid.TryParse(userId, out var id))
            return Unauthorized();

        var result = await _sender.Send(new GetMeQuery(id), cancellationToken);
        return ToActionResult(result);
    }

    [AllowAnonymous]
    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh(RefreshTokenRequest request, CancellationToken cancellationToken)
    {
        var result = await _sender.Send(new RefreshTokenCommand(request), cancellationToken);
        return ToActionResult(result);
    }

    [Authorize]
    [HttpPost("logout")]
    public async Task<IActionResult> Logout(LogoutRequest request, CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue("UserId");

        if (!Guid.TryParse(userId, out var id))
            return Unauthorized();

        var result = await _sender.Send(new LogoutCommand(id, request), cancellationToken);

        if (!result.IsSuccess)
            return StatusCode(result.Error.StatusCode,
                new { code = result.Error.Code, message = result.Error.Message });

        return NoContent();
    }

    private IActionResult ToActionResult<T>(
        DonationHub.Application.Common.Results.Result<T> result)
    {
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
