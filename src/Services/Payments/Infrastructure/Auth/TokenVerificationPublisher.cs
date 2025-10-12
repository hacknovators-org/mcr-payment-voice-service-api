using Azure.Messaging.ServiceBus;
using System.Text.Json;

namespace MicrVoicePaymentsService.Services.Payments.Infrastructure.Auth;

public class TokenVerificationPublisher
{
    private readonly ServiceBusClient _client;
    private readonly ILogger<TokenVerificationPublisher> _logger;
    private readonly string _queueName;

    public TokenVerificationPublisher(ServiceBusClient client, IConfiguration config, ILogger<TokenVerificationPublisher> logger)
    {
        _client = client;
        _logger = logger;
        _queueName = config["ServiceBus:TokenVerificationQueue"] ?? "token-verification-request";
    }

    public async Task PublishTokenVerificationAsync(string token, string requestId)
    {
        var sender = _client.CreateSender(_queueName);
        var payload = JsonSerializer.Serialize(new { accessToken = token, requestId });
        var message = new ServiceBusMessage(payload)
        {
            ContentType = "application/json",
            MessageId = requestId,
            CorrelationId = requestId
        };

        await sender.SendMessageAsync(message);
        _logger.LogInformation("Published token verification: {RequestId}", requestId);
    }
}