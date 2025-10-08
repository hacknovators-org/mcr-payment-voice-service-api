namespace MicrVoicePaymentsService.Services.Payments.Application.DTOs;

public sealed record PaymentCommand(
decimal Amount,
string Currency,
string? RecipientName,
string? RecipientMsisdn,
string? Note,
string Rail = "mpesa",
string Reference = "");