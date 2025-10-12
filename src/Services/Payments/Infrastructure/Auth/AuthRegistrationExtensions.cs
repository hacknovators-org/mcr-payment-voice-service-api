namespace MicrVoicePaymentsService.Services.Payments.Infrastructure.Auth;

public static class AuthRegistrationExtensions
{
    public static IServiceCollection AddAuthServices(this IServiceCollection services, IConfiguration config)
    {
        services.AddSingleton<TokenVerificationPublisher>();
        services.AddScoped<IAuthServiceClient, AuthServiceClient>();
        services.AddHostedService<UserDetailsConsumer>();

        return services;
    }
}