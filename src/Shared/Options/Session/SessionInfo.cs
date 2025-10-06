namespace MicrVoicePaymentsService.Shared.Options.Session;

public sealed record SessionInfo(
    string AccessToken,
    string RefreshToken,
    int ExpiresIn
);