using Azure.Messaging.ServiceBus;
using System.Collections.Concurrent;
using System.Text.Json;
using MicrVoicePaymentsService.Services.Payments.Application.DTOs.Auth;

namespace MicrVoicePaymentsService.Services.Payments.Infrastructure.Auth;

public class UserDetailsConsumer : BackgroundService
{
    private readonly ServiceBusClient _client;
    private readonly ILogger<UserDetailsConsumer> _logger;
    private readonly string _queueName;
    private static readonly ConcurrentDictionary<string, TaskCompletionSource<UserDto?>> _pendingRequests = new();

    public UserDetailsConsumer(ServiceBusClient client, IConfiguration config, ILogger<UserDetailsConsumer> logger)
    {
        _client = client;
        _logger = logger;
        _queueName = config["ServiceBus:UserDetailsQueue"] ?? "user-details-response";
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var processor = _client.CreateProcessor(_queueName, new ServiceBusProcessorOptions());
        processor.ProcessMessageAsync += ProcessMessageAsync;
        processor.ProcessErrorAsync += ProcessErrorAsync;

        await processor.StartProcessingAsync(stoppingToken);
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }

    private async Task ProcessMessageAsync(ProcessMessageEventArgs args)
    {
        var body = args.Message.Body.ToString();
        var correlationId = args.Message.CorrelationId;

        _logger.LogInformation("Received user details: {CorrelationId}", correlationId);

        var userDto = JsonSerializer.Deserialize<UserDto>(body, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

        if (_pendingRequests.TryRemove(correlationId, out var tcs))
        {
            tcs.SetResult(userDto);
        }

        await args.CompleteMessageAsync(args.Message);
    }

    private Task ProcessErrorAsync(ProcessErrorEventArgs args)
    {
        _logger.LogError(args.Exception, "Error processing user details");
        return Task.CompletedTask;
    }

    public static Task<UserDto?> WaitForUserDetailsAsync(string requestId, TimeSpan timeout)
    {
        var tcs = new TaskCompletionSource<UserDto?>();
        _pendingRequests[requestId] = tcs;

        Task.Delay(timeout).ContinueWith(_ =>
        {
            if (_pendingRequests.TryRemove(requestId, out var pendingTcs))
            {
                pendingTcs.TrySetResult(null);
            }
        });

        return tcs.Task;
    }
}