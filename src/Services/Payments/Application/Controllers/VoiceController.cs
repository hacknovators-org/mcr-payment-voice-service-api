using Microsoft.AspNetCore.Mvc;
using MicrVoicePaymentsService.Services.Payments.Application.DTOs;
using MicrVoicePaymentsService.Services.Payments.Application.Services;

namespace MicrVoicePaymentsService.Services.Payments.Application.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VoiceController : ControllerBase
{
    private readonly IVoiceCommandProcessor _voiceProcessor;

    public VoiceController(IVoiceCommandProcessor voiceProcessor)
    {
        _voiceProcessor = voiceProcessor;
    }

    [HttpGet("test")]
    public IActionResult Test() => Ok(new { message = "Voice controller is working", timestamp = DateTime.UtcNow });

    [HttpPost("process")]
    public async Task<IActionResult> ProcessVoiceCommand([FromBody] VoiceCommandRequest request)
    {
        if (request?.AudioData == null)
            return BadRequest(new { success = false, errorMessage = "AudioData is required" });

        var result = await _voiceProcessor.ProcessVoiceCommandAsync(request);
        return Ok(result);
    }
}