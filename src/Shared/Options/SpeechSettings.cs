using System.ComponentModel.DataAnnotations;

namespace MicrVoicePaymentsService.Shared.Options;

public sealed class SpeechSettings
{
    [Required] public string SpeechKey { get; init; } = default!;
    [Required] public string SpeechRegion { get; init; } = "northeurope";
    public string Language { get; init; } = "sw-KE";
    public string[] SupportedLanguages { get; init; } = ["sw-KE", "en-KE", "en-US"];
    public Dictionary<string, string[]> PhraseHints { get; init; } = new()
    {
        ["sw-KE"] = ["tuma", "lipa", "pesa", "shilingi", "M-Pesa", "Daraja", "paybill", "till", "chakula", "kodi", "nauli", "angalia", "salio", "kwa", "ya", "elfu", "mia",
                     "hebu", "mbeca", "or", "ne", "khusia", "tsimbeka", "guka", "nyawira", "chelezo", "hela", "gakindu", "riika", "mondo", "sente"],
        ["en-KE"] = ["send", "money", "shillings", "bob", "M-Pesa", "Daraja", "paybill", "till", "matatu", "fare", "check", "balance", "thousand", "hundred",
                     "cash", "dough", "mullah", "coins", "notes", "change"],
        ["en-US"] = ["send", "money", "M-Pesa", "Daraja", "paybill", "till", "lunch", "rent", "fare", "check", "balance"]
    };
    
    public Dictionary<string, string[]> CommunityPhrases { get; init; } = new()
    {
        ["kikuyu"] = ["tuma", "mbeca", "M-Pesa", "angalia", "hebu", "nyawira", "guka", "riika", "gakindu", "chelezo", "hela", "igana", "ngiri"],
        ["luo"] = ["or", "pesa", "M-Pesa", "ne", "mondo", "sente", "neno", "kwan", "aluora", "chilo", "piny"],
        ["luhya"] = ["khusia", "tsimbeka", "M-Pesa", "lire", "sente", "omwana", "khulola", "shilingi", "elfu"],
        ["kalenjin"] = ["tum", "pesa", "M-Pesa", "ngolong", "sente", "mising", "arawet"],
        ["kamba"] = ["tuma", "mbesa", "M-Pesa", "lola", "sente", "ngwatanio", "syindu"],
        ["kisii"] = ["tuma", "mbesa", "M-Pesa", "rora", "sente", "chinsoni", "omogusii"],
        ["meru"] = ["tuma", "mbeca", "M-Pesa", "rora", "sente", "gatugi", "mwalimu"]
    };
}