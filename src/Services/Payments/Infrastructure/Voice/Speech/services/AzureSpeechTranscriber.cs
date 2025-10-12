using Microsoft.CognitiveServices.Speech;
using Microsoft.CognitiveServices.Speech.Audio;
using MicrVoicePaymentsService.Shared.Options;
using MicrVoicePaymentsService.Infrastructure.Voice.Speech.interfaces;

namespace MicrVoicePaymentsService.Services.Payments.Infrastructure.Voice.Speech.Services;

public sealed class AzureSpeechTranscriber : ITranscriptionService
{
    private readonly SpeechSettings _settings;
    private readonly ILogger<AzureSpeechTranscriber> _logger;

    public AzureSpeechTranscriber(SpeechSettings settings, ILogger<AzureSpeechTranscriber> logger)
    {
        _settings = settings;
        _logger = logger;
    }

    public async Task<string> TranscribeOnceAsync(Stream  wavFile, CancellationToken ct = default)
    {
        var tempPath = Path.Combine(Path.GetTempPath(), $"voice_{Guid.NewGuid():N}.wav");
        
        try
        {
            await using (var fs = File.Create(tempPath))
                await wavFile.CopyToAsync(fs, ct);

            var config = SpeechConfig.FromSubscription(_settings.SpeechKey, _settings.SpeechRegion);
            if (!string.IsNullOrWhiteSpace(_settings.Language)) 
                config.SpeechRecognitionLanguage = _settings.Language;

            using var audioConfig = AudioConfig.FromWavFileInput(tempPath);
            using var recognizer = new SpeechRecognizer(config, audioConfig);

            if (_settings.PhraseHints?.ContainsKey(_settings.Language) == true)
            {
                var phraseList = PhraseListGrammar.FromRecognizer(recognizer);
                foreach (var phrase in _settings.PhraseHints[_settings.Language])
                    phraseList.AddPhrase(phrase);
            }

            var result = await recognizer.RecognizeOnceAsync().WaitAsync(ct);
            return result.Reason == ResultReason.RecognizedSpeech ? result.Text : string.Empty;
        }
        finally
        {
            try { File.Delete(tempPath); } catch { }
        }
    }
}