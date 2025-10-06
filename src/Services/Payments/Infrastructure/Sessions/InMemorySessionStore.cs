using System.Collections.Concurrent;
using MicrVoicePaymentsService.Shared.Options.Session;

namespace MicrVoicePaymentsService.Services.Payments.Infrastructure.Sessions;

public sealed class InMemorySessionStore : ISessionStore
{
private readonly ConcurrentDictionary<Guid, (SessionInfo session, DateTimeOffset expires)> _cache = new();


public Task SetAsync(Guid userId, SessionInfo session, TimeSpan ttl)
{
_cache[userId] = (session, DateTimeOffset.UtcNow.Add(ttl));
return Task.CompletedTask;
}


public Task<SessionInfo?> GetAsync(Guid userId)
{
if (_cache.TryGetValue(userId, out var entry) && entry.expires > DateTimeOffset.UtcNow)
return Task.FromResult<SessionInfo?>(entry.session);


_cache.TryRemove(userId, out _);
return Task.FromResult<SessionInfo?>(null);
}
}