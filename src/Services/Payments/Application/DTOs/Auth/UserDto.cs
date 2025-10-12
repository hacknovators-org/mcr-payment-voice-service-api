namespace MicrVoicePaymentsService.Services.Payments.Application.DTOs.Auth;

public record UserDto(
    Guid Id,
    string Email,
    string? PhoneNumber,
    string? Role
);

public record VerifyTokenRequest(string AccessToken);

public record UserVerificationResponse(bool Success, string Message, UserDto? User);