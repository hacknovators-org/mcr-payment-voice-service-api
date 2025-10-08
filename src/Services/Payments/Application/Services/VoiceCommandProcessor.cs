using MicrVoicePaymentsService.Services.Payments.Application.DTOs;
using MicrVoicePaymentsService.Infrastructure.Voice.Speech.interfaces;

namespace MicrVoicePaymentsService.Services.Payments.Application.Services;

public class VoiceCommandProcessor : IVoiceCommandProcessor
{
    private readonly ITranscriptionService _transcriptionService;
    private readonly ICommandBuilder _commandBuilder;

    public VoiceCommandProcessor(ITranscriptionService transcriptionService, ICommandBuilder commandBuilder)
    {
        _transcriptionService = transcriptionService;
        _commandBuilder = commandBuilder;
    }

    public async Task<VoiceCommandResponse> ProcessVoiceCommandAsync(VoiceCommandRequest request, CancellationToken ct = default)
    {
        try
        {
            var audioBytes = Convert.FromBase64String(request.AudioData);
            using var audioStream = new MemoryStream(audioBytes);
            
            var transcribedText = await _transcriptionService.TranscribeOnceAsync(audioStream, ct);
            
            if (string.IsNullOrWhiteSpace(transcribedText))
                return new VoiceCommandResponse(false, null, null, "No speech detected");

            var command = await _commandBuilder.BuildCommandAsync(transcribedText, ct);
            return new VoiceCommandResponse(true, transcribedText, command, null);
        }
        catch (Exception ex)
        {
            return new VoiceCommandResponse(false, null, null, ex.Message);
        }
    }
}