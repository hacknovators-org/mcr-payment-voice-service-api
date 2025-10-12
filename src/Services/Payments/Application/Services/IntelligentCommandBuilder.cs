using System.Text.RegularExpressions;
using MicrVoicePaymentsService.Services.Payments.Application.DTOs;

namespace MicrVoicePaymentsService.Services.Payments.Application.Services;

public class IntelligentCommandBuilder : ICommandBuilder
{
    private readonly Dictionary<string, string[]> _sendKeywords = new()
    {
        ["english"] = ["send", "transfer", "give", "pay"],
        ["swahili"] = ["tuma", "peleka", "lipa"],
        ["kikuyu"] = ["tuma", "hebu", "nyawira"],
        ["luo"] = ["or", "chiwone", "mi"],
        ["luhya"] = ["khusia", "khulola"],
        ["kamba"] = ["tuma", "lola"],
        ["kisii"] = ["tuma", "rora"],
        ["meru"] = ["tuma", "rora"]
    };

    private readonly Dictionary<string, string[]> _moneyKeywords = new()
    {
        ["english"] = ["money", "cash", "shillings", "bob", "dollars", "euros"],
        ["swahili"] = ["pesa", "shilingi", "fedha"],
        ["kikuyu"] = ["mbeca", "chelezo", "hela"],
        ["luo"] = ["pesa", "mondo", "sente"],
        ["luhya"] = ["tsimbeka", "sente", "lire"],
        ["kamba"] = ["mbesa", "sente"],
        ["kisii"] = ["mbesa", "sente"],
        ["meru"] = ["mbeca", "sente"]
    };

    private readonly Dictionary<string, string[]> _balanceKeywords = new()
    {
        ["english"] = ["balance", "check", "show", "account"],
        ["swahili"] = ["salio", "angalia", "onyesha"],
        ["kikuyu"] = ["rora", "angalia", "ona"],
        ["luo"] = ["mondo", "neno", "ne"],
        ["luhya"] = ["lire", "rora"],
        ["kamba"] = ["lola", "angalia"],
        ["kisii"] = ["rora", "angalia"],
        ["meru"] = ["rora", "angalia"]
    };

    private readonly Dictionary<string, string[]> _toKeywords = new()
    {
        ["english"] = ["to", "for"],
        ["swahili"] = ["kwa", "kwenda"],
        ["kikuyu"] = ["kwa", "haraka"],
        ["luo"] = ["ne", "gi"],
        ["luhya"] = ["khu"],
        ["kamba"] = ["kwa"],
        ["kisii"] = ["kwa"],
        ["meru"] = ["kwa"]
    };

    public Task<PaymentCommandDto?> BuildCommandAsync(string transcribedText, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(transcribedText))
            return Task.FromResult<PaymentCommandDto?>(null);

        var text = transcribedText.ToLowerInvariant().Trim();
        
        // Check for balance command first
        if (ContainsAnyKeyword(text, _balanceKeywords))
        {
            return Task.FromResult<PaymentCommandDto?>(new PaymentCommandDto("balance", null, null, null));
        }

        // Check for send money command
        if (ContainsAnyKeyword(text, _sendKeywords) || ContainsAnyKeyword(text, _moneyKeywords))
        {
            return ParseSendCommand(text);
        }

        return Task.FromResult<PaymentCommandDto?>(null);
    }

    private Task<PaymentCommandDto?> ParseSendCommand(string text)
    {
        // Extract amount using flexible patterns
        var amount = ExtractAmount(text);
        
        // Extract recipient name
        var recipient = ExtractRecipient(text);
        
        // Extract reference/purpose
        var reference = ExtractReference(text);

        // If we have send keywords but missing details, create partial command
        if (amount.HasValue || !string.IsNullOrEmpty(recipient) || ContainsAnyKeyword(text, _sendKeywords))
        {
            return Task.FromResult<PaymentCommandDto?>(new PaymentCommandDto(
                "send", 
                amount ?? 0, 
                recipient ?? "unknown", 
                reference ?? "payment"
            ));
        }

        return Task.FromResult<PaymentCommandDto?>(null);
    }

    private decimal? ExtractAmount(string text)
    {
        // Match various number formats: 100, 1000, 100.50, 1,000, etc.
        var numberPatterns = new[]
        {
            @"(\d{1,3}(?:,\d{3})*(?:\.\d{2})?)",
            @"(\d+(?:\.\d{2})?)",
            @"(\d+)"
        };

        foreach (var pattern in numberPatterns)
        {
            var matches = Regex.Matches(text, pattern);
            foreach (Match match in matches)
            {
                var numberStr = match.Groups[1].Value.Replace(",", "");
                if (decimal.TryParse(numberStr, out var amount) && amount > 0)
                {
                    return amount;
                }
            }
        }

        return null;
    }

    private string? ExtractRecipient(string text)
    {
        // Look for names after "to/kwa/ne" keywords
        var toKeywords = _toKeywords.Values.SelectMany(x => x).ToArray();
        
        foreach (var keyword in toKeywords)
        {
            var pattern = $@"{keyword}\s+([a-zA-Z]+(?:\s+[a-zA-Z]+)?)";
            var match = Regex.Match(text, pattern, RegexOptions.IgnoreCase);
            if (match.Success)
            {
                return match.Groups[1].Value.Trim();
            }
        }

        // Look for any name-like words (more flexible)
        var namePattern = @"\b([a-zA-Z]{2,}(?:\s+[a-zA-Z]{2,})?)\b";
        var nameMatches = Regex.Matches(text, namePattern, RegexOptions.IgnoreCase);
        
        // Skip common words and return first potential name
        var skipWords = new[] { "tuma", "pesa", "send", "money", "kwa", "to", "for", "ya", "ne" };
        foreach (Match match in nameMatches)
        {
            var word = match.Groups[1].Value.Trim().ToLower();
            if (!skipWords.Contains(word) && word.Length > 2)
            {
                return match.Groups[1].Value.Trim();
            }
        }

        return null;
    }

    private string? ExtractReference(string text)
    {
        // Look for purpose after "for/kwa/ya" keywords
        var forKeywords = new[] { "for", "kwa", "ya", "because", "sababu" };
        
        foreach (var keyword in forKeywords)
        {
            var pattern = $@"{keyword}\s+(.+)$";
            var match = Regex.Match(text, pattern, RegexOptions.IgnoreCase);
            if (match.Success)
            {
                return match.Groups[1].Value.Trim();
            }
        }

        return null;
    }

    private bool ContainsAnyKeyword(string text, Dictionary<string, string[]> keywordGroups)
    {
        return keywordGroups.Values
            .SelectMany(keywords => keywords)
            .Any(keyword => text.Contains(keyword, StringComparison.OrdinalIgnoreCase));
    }
}