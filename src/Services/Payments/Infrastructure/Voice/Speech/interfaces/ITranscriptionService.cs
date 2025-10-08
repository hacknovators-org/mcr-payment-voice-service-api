namespace MicrVoicePaymentsService.Infrastructure.Voice.Speech.interfaces;

public interface ITranscriptionService
{
    Task<string> TranscribeOnceAsync(Stream wavFile, CancellationToken ct = default);
}