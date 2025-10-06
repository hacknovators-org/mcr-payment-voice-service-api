using Microsoft.AspNetCore.Mvc;
using MicrVoicePaymentsService.Shared.Options.Session;

namespace MicrVoicePaymentsService.Services.Payments.Application.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SessionController : ControllerBase
{
    private readonly ISessionStore _sessionStore;

    public SessionController(ISessionStore sessionStore)
    {
        _sessionStore = sessionStore;
    }

    [HttpGet("{userId:guid}")]
    public async Task<IActionResult> GetUserSession(Guid userId)
    {
        var session = await _sessionStore.GetAsync(userId);
        
        if (session is null)
        {
            return NotFound(new 
            { 
                success = false, 
                message = $"No active session found for user {userId}" 
            });
        }
        
        return Ok(new 
        { 
            success = true, 
            message = "Session found",
            data = new
            {
                userId,
                accessToken = session.AccessToken,
                refreshToken = session.RefreshToken,
                expiresIn = session.ExpiresIn
            }
        });
    }
}