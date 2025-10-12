using Microsoft.AspNetCore.Mvc;
using MicrVoicePaymentsService.Services.Payments.Application.DTOs.Auth;
using MicrVoicePaymentsService.Services.Payments.Infrastructure.Auth;

namespace MicrVoicePaymentsService.Services.Payments.Application.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthServiceClient _authClient;

    public AuthController(IAuthServiceClient authClient)
    {
        _authClient = authClient;
    }

    [HttpPost("verify")]
    public async Task<IActionResult> VerifyToken([FromBody] VerifyTokenRequest request)
    {
        var user = await _authClient.VerifyTokenAsync(request.AccessToken);
        
        if (user == null)
            return Unauthorized(new { success = false, message = "Invalid or expired token" });

        return Ok(new { success = true, message = "Token verified", user });
    }

    [HttpGet("me")]
    public IActionResult GetCurrentUser()
    {
        var user = HttpContext.Items["User"] as UserDto;
        
        if (user == null)
            return Unauthorized(new { success = false, message = "User not authenticated" });

        return Ok(new { success = true, user });
    }
}