using MicrVoicePaymentsService.Services.Payments.Application.DTOs;

namespace MicrVoicePaymentsService.Services.Payments.Application.Services;

public interface IVoiceCommandProcessor
{
    Task<VoiceCommandResponse> ProcessVoiceCommandAsync(VoiceCommandRequest request, CancellationToken ct = default);
}