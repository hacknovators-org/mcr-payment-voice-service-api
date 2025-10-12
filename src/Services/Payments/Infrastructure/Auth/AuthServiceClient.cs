using MicrVoicePaymentsService.Services.Payments.Application.DTOs.Auth;

namespace MicrVoicePaymentsService.Services.Payments.Infrastructure.Auth;

public class AuthServiceClient : IAuthServiceClient
{
    private readonly TokenVerificationPublisher _publisher;
    private readonly ILogger<AuthServiceClient> _logger;

    public AuthServiceClient(TokenVerificationPublisher publisher, ILogger<AuthServiceClient> logger)
    {
        _publisher = publisher;
        _logger = logger;
    }

    public async Task<UserDto?> VerifyTokenAsync(string accessToken, CancellationToken ct = default)
    {
        try
        {
            var requestId = Guid.NewGuid().ToString();
            await _publisher.PublishTokenVerificationAsync(accessToken, requestId);
            
            var userDto = await UserDetailsConsumer.WaitForUserDetailsAsync(requestId, TimeSpan.FromSeconds(10));
            return userDto;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to verify token");
            return null;
        }
    }
}