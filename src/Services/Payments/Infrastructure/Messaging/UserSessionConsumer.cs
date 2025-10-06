using System.Text.Json;
using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MicrVoicePaymentsService.Shared.Options.Session;
using MicrVoicePaymentsService.Shared.Options;

namespace MicrVoicePaymentsService.Services.Payments.Infrastructure.Messaging;

public sealed class UserSessionConsumer : BackgroundService
{
private readonly ServiceBusProcessor _processor;
private readonly ISessionStore _store;
private readonly ILogger<UserSessionConsumer> _logger;


public UserSessionConsumer(
ServiceBusClient client,
ServiceBusSettings settings,
ISessionStore store,
ILogger<UserSessionConsumer> logger)
{
_store = store;
_logger = logger;


_processor = client.CreateProcessor(settings.QueueName,
new ServiceBusProcessorOptions
{
MaxConcurrentCalls = 4,
AutoCompleteMessages = false
});
}


protected override Task ExecuteAsync(CancellationToken stoppingToken)
{
_processor.ProcessMessageAsync += HandleMessageAsync;
_processor.ProcessErrorAsync += ErrorHandler;
return _processor.StartProcessingAsync(stoppingToken);
}


private async Task HandleMessageAsync(ProcessMessageEventArgs args)
{
try
{
var authEvent = JsonSerializer.Deserialize<AuthEvent>(args.Message.Body);
if (authEvent is null)
{
_logger.LogWarning("AuthEvent deserialization returned null – abandoning message");
await args.AbandonMessageAsync(args.Message);
return;
}


var ttl = TimeSpan.FromSeconds(authEvent.ExpiresIn);
var session = new SessionInfo(authEvent.AccessToken, authEvent.RefreshToken, authEvent.ExpiresIn);
var userId = Guid.Parse(authEvent.User.Id);
await _store.SetAsync(userId, session, ttl);


await args.CompleteMessageAsync(args.Message);
_logger.LogInformation("✅ Cached session for user {Email} (ID: {UserId}) - Event: {EventType}, Expires in: {TTL}", 
    authEvent.User.Email, authEvent.User.Id, authEvent.EventType, ttl);
}
catch (Exception ex)
{
_logger.LogError(ex, "Failed processing user-authenticated message");
await args.AbandonMessageAsync(args.Message);
}
}


private Task ErrorHandler(ProcessErrorEventArgs args)
{
_logger.LogError(args.Exception, "Service Bus processing error: {ErrorSource}", args.ErrorSource);
return Task.CompletedTask;
}


public override async Task StopAsync(CancellationToken cancellationToken)
{
await _processor.StopProcessingAsync(cancellationToken);
await base.StopAsync(cancellationToken);
}
}