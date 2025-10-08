using MicrVoicePaymentsService.Services.Payments.Application.DTOs;

namespace MicrVoicePaymentsService.Services.Payments.Application.Services;

public interface ICommandBuilder
{
    Task<PaymentCommandDto?> BuildCommandAsync(string transcribedText, CancellationToken ct = default);
}