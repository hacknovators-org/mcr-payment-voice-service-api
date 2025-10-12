using MicrVoicePaymentsService.Services.Payments.Application.DTOs.Auth;

namespace MicrVoicePaymentsService.Services.Payments.Infrastructure.Auth;

public interface IAuthServiceClient
{
    Task<UserDto?> VerifyTokenAsync(string accessToken, CancellationToken ct = default);
}