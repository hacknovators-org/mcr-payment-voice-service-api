using Microsoft.AspNetCore.Mvc;

namespace MicrVoicePaymentsService.Services.Payments.Application.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult GetHealth()
    {
        return Ok(new 
        { 
            status = "healthy", 
            service = "micr-voice-payments-service",
            timestamp = DateTime.UtcNow 
        });
    }
}