using System.Text.RegularExpressions;
using MicrVoicePaymentsService.Services.Payments.Application.DTOs;

namespace MicrVoicePaymentsService.Services.Payments.Application.Services;

public class RegexCommandBuilder : ICommandBuilder
{
    public Task<PaymentCommandDto?> BuildCommandAsync(string transcribedText, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(transcribedText))
            return Task.FromResult<PaymentCommandDto?>(null);

        var text = transcribedText.ToLowerInvariant();
        
        // English patterns
        var sendMatch = Regex.Match(text, @"send\s+(\d+(?:\.\d{2})?)\s+to\s+(\w+)(?:\s+for\s+(.+))?");
        if (sendMatch.Success)
        {
            return Task.FromResult<PaymentCommandDto?>(new PaymentCommandDto(
                "send", decimal.Parse(sendMatch.Groups[1].Value), sendMatch.Groups[2].Value, sendMatch.Groups[3].Value
            ));
        }

        // Swahili patterns - flexible "tuma" with "shilingi"
        var tumaMatch = Regex.Match(text, @"tuma\s+(?:shilingi\s+)?(\d+(?:[,.]\d{3})*(?:\.\d{2})?)\s+kwa\s+(\w+)(?:\s+(?:kwa|ya)\s+(.+))?");
        if (tumaMatch.Success)
        {
            var amount = tumaMatch.Groups[1].Value.Replace(",", "");
            return Task.FromResult<PaymentCommandDto?>(new PaymentCommandDto(
                "send", decimal.Parse(amount), tumaMatch.Groups[2].Value, tumaMatch.Groups[3].Value
            ));
        }

        // Alternative Swahili pattern - "lipa" for send
        var lipaMatch = Regex.Match(text, @"lipa\s+(\d+(?:[,.]\d{3})*(?:\.\d{2})?)\s+(?:ya\s+)?shilingi\s+kwa\s+(\w+)(?:\s+(?:kwa|ya)\s+(.+))?");
        if (lipaMatch.Success)
        {
            var amount = lipaMatch.Groups[1].Value.Replace(",", "");
            return Task.FromResult<PaymentCommandDto?>(new PaymentCommandDto(
                "send", decimal.Parse(amount), lipaMatch.Groups[2].Value, lipaMatch.Groups[3].Value
            ));
        }

        // Kenyan English with "bob" (slang for shilling)
        var bobMatch = Regex.Match(text, @"send\s+(\d+(?:[,.]\d{3})*(?:\.\d{2})?)\s+bob\s+to\s+(\w+)(?:\s+for\s+(.+))?");
        if (bobMatch.Success)
        {
            var amount = bobMatch.Groups[1].Value.Replace(",", "");
            return Task.FromResult<PaymentCommandDto?>(new PaymentCommandDto(
                "send", decimal.Parse(amount), bobMatch.Groups[2].Value, bobMatch.Groups[3].Value
            ));
        }

        // Community language patterns - Kikuyu "hebu tuma mbeca"
        var kikuyuMatch = Regex.Match(text, @"(?:hebu\s+)?tuma\s+(?:mbeca\s+)?(\d+(?:[,.]\d{3})*(?:\.\d{2})?)\s+(?:kwa|to)\s+(\w+)(?:\s+(?:kwa|for)\s+(.+))?");
        if (kikuyuMatch.Success)
        {
            var amount = kikuyuMatch.Groups[1].Value.Replace(",", "");
            return Task.FromResult<PaymentCommandDto?>(new PaymentCommandDto(
                "send", decimal.Parse(amount), kikuyuMatch.Groups[2].Value, kikuyuMatch.Groups[3].Value
            ));
        }

        // Luo pattern "or pesa"
        var luoMatch = Regex.Match(text, @"or\s+(?:pesa\s+)?(\d+(?:[,.]\d{3})*(?:\.\d{2})?)\s+(?:ne|to)\s+(\w+)(?:\s+(?:ne|for)\s+(.+))?");
        if (luoMatch.Success)
        {
            var amount = luoMatch.Groups[1].Value.Replace(",", "");
            return Task.FromResult<PaymentCommandDto?>(new PaymentCommandDto(
                "send", decimal.Parse(amount), luoMatch.Groups[2].Value, luoMatch.Groups[3].Value
            ));
        }

        var payBillMatch = Regex.Match(text, @"pay\s+bill\s+(\d+)\s+(\d+(?:\.\d{2})?)(?:\s+for\s+(.+))?");
        if (payBillMatch.Success)
        {
            return Task.FromResult<PaymentCommandDto?>(new PaymentCommandDto(
                "paybill", decimal.Parse(payBillMatch.Groups[2].Value), payBillMatch.Groups[1].Value, payBillMatch.Groups[3].Value
            ));
        }

        // Swahili paybill - "lipa bili"
        var lipaBillMatch = Regex.Match(text, @"lipa\s+bili\s+(\d+)\s+(\d+(?:\.\d{2})?)(?:\s+kwa\s+(.+))?");
        if (lipaBillMatch.Success)
        {
            return Task.FromResult<PaymentCommandDto?>(new PaymentCommandDto(
                "paybill", decimal.Parse(lipaBillMatch.Groups[2].Value), lipaBillMatch.Groups[1].Value, lipaBillMatch.Groups[3].Value
            ));
        }

        if (text.Contains("check balance") || text.Contains("my balance") || text.Contains("angalia salio") || text.Contains("salio yangu") ||
            text.Contains("rora mbeca") || text.Contains("lola sente") || text.Contains("ngolong") || text.Contains("mondo"))
        {
            return Task.FromResult<PaymentCommandDto?>(new PaymentCommandDto("balance", null, null, null));
        }

        return Task.FromResult<PaymentCommandDto?>(null);
    }
}