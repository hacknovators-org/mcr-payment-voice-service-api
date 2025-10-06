using System.ComponentModel.DataAnnotations;

namespace MicrVoicePaymentsService.Shared.Options;

public sealed class ServiceBusSettings
{
    [Required] public string ConnectionString { get; init; } = default!;
    public string QueueName { get; init; } = "user-authenticated";
}