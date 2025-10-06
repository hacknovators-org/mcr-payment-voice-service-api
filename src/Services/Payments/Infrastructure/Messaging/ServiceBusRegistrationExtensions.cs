using Azure.Messaging.ServiceBus;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MicrVoicePaymentsService.Shared.Options;
using MicrVoicePaymentsService.Shared.Options.Session;
using MicrVoicePaymentsService.Services.Payments.Infrastructure.Sessions;

namespace MicrVoicePaymentsService.Services.Payments.Infrastructure.Messaging;

public static class ServiceBusRegistrationExtensions
{
public static IServiceCollection AddServiceBus(this IServiceCollection services, IConfiguration config)
{
var settings = config.GetSection("ServiceBus").Get<ServiceBusSettings>()
?? throw new InvalidOperationException("Missing ServiceBus section in configuration");
services.AddSingleton(settings);
services.AddSingleton(_ => new ServiceBusClient(settings.ConnectionString));
services.AddSingleton<ISessionStore, InMemorySessionStore>();
services.AddHostedService<UserSessionConsumer>();


return services;
}
}