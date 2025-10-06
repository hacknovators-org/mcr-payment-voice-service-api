using System.Text.Json.Serialization;

namespace MicrVoicePaymentsService.Services.Payments.Infrastructure.Messaging;

internal sealed record AuthEvent
{
    [JsonPropertyName("eventType")]
    public string EventType { get; init; } = default!;
    
    [JsonPropertyName("user")]
    public AuthUser User { get; init; } = default!;
    
    [JsonPropertyName("accessToken")]
    public string AccessToken { get; init; } = default!;
    
    [JsonPropertyName("refreshToken")]
    public string RefreshToken { get; init; } = default!;
    
    [JsonPropertyName("tokenType")]
    public string TokenType { get; init; } = default!;
    
    [JsonPropertyName("expiresIn")]
    public int ExpiresIn { get; init; }
    
    [JsonPropertyName("expiresAt")]
    public int ExpiresAt { get; init; }
    
    [JsonPropertyName("timestamp")]
    public string Timestamp { get; init; } = default!;
}

internal sealed record AuthUser
{
    [JsonPropertyName("id")]
    public string Id { get; init; } = default!;
    
    [JsonPropertyName("email")]
    public string Email { get; init; } = default!;
    
    [JsonPropertyName("email_confirmed_at")]
    public string? EmailConfirmedAt { get; init; }
    
    [JsonPropertyName("created_at")]
    public string? CreatedAt { get; init; }
    
    [JsonPropertyName("updated_at")]
    public string? UpdatedAt { get; init; }
}