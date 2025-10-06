namespace MicrVoicePaymentsService.Shared.Options.Session;

public interface ISessionStore
{
Task SetAsync(Guid userId, SessionInfo session, TimeSpan ttl);
Task<SessionInfo?> GetAsync(Guid userId);
}