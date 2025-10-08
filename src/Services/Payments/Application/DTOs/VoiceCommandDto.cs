namespace MicrVoicePaymentsService.Services.Payments.Application.DTOs;

public record VoiceCommandRequest(string AudioData, string Format = "wav");

public record VoiceCommandResponse(
    bool Success,
    string? TranscribedText,
    PaymentCommandDto? Command,
    string? ErrorMessage
);

public record PaymentCommandDto(
    string Action,
    decimal? Amount,
    string? Recipient,
    string? Reference
);