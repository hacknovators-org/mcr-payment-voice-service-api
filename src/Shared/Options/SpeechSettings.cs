using System.ComponentModel.DataAnnotations;
using MicrVoicePaymentsService.Shared.Options;

namespace MicrVoicePaymentsService.Shared.Options;


/// <summary>
/// Strongly-typed options for Azure Speech + optional phrase hints.
/// </summary>
public sealed class SpeechSettings
{
    [Required] public string SpeechKey { get; init; } = default!;
    [Required] public string SpeechRegion { get; init; } = "northeurope";


    public string? Language { get; init; } = "en-US";


    public string[] PhraseHints { get; init; } = ["Collins", "M-Pesa", "Daraja", "paybill", "till", "lunch", "rent", "fare"];


    public bool EnableWhisperFallback { get; init; } = false;
}