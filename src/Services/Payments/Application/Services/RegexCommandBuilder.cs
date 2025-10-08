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
        
        var sendMatch = Regex.Match(text, @"send\s+(\d+(?:\.\d{2})?)\s+to\s+(\w+)(?:\s+for\s+(.+))?");
        if (sendMatch.Success)
        {
            return Task.FromResult<PaymentCommandDto?>(new PaymentCommandDto(
                "send",
                decimal.Parse(sendMatch.Groups[1].Value),
                sendMatch.Groups[2].Value,
                sendMatch.Groups[3].Value
            ));
        }

        var payBillMatch = Regex.Match(text, @"pay\s+bill\s+(\d+)\s+(\d+(?:\.\d{2})?)(?:\s+for\s+(.+))?");
        if (payBillMatch.Success)
        {
            return Task.FromResult<PaymentCommandDto?>(new PaymentCommandDto(
                "paybill",
                decimal.Parse(payBillMatch.Groups[2].Value),
                payBillMatch.Groups[1].Value,
                payBillMatch.Groups[3].Value
            ));
        }

        if (text.Contains("check balance") || text.Contains("my balance"))
        {
            return Task.FromResult<PaymentCommandDto?>(new PaymentCommandDto(
                "balance", null, null, null
            ));
        }

        return Task.FromResult<PaymentCommandDto?>(null);
    }
}