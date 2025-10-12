using MicrVoicePaymentsService.Shared.Options;
using MicrVoicePaymentsService.Infrastructure.Voice.Speech.interfaces;
using MicrVoicePaymentsService.Services.Payments.Infrastructure.Voice.Speech.Services;
using MicrVoicePaymentsService.Services.Payments.Application.Services;

namespace MicrVoicePaymentsService.Services.Voice.Infrastructure.Speech;

public static class SpeechRegistrationExtensions
{
    public static IServiceCollection AddVoiceModule(this IServiceCollection services, IConfiguration cfg)
    {
        var settings = cfg.GetSection("Speech").Get<SpeechSettings>()
            ?? throw new InvalidOperationException("Missing Speech section in configuration");
        
        services.AddSingleton(settings);
        services.AddScoped<ITranscriptionService, AzureSpeechTranscriber>();
        services.AddScoped<ICommandBuilder, IntelligentCommandBuilder>();
        services.AddScoped<IVoiceCommandProcessor, VoiceCommandProcessor>();
        
        return services;
    }
}