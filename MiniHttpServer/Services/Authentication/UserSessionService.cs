using System.Collections.Concurrent;
using MiniHttpServer.Framework.Authentication;

namespace MiniHttpServer.Services.Authentication;
public sealed class UserSessionService : IUserSessionService
{
    public static readonly TimeSpan DefaultLifetime = TimeSpan.FromMinutes(30);

    private readonly ConcurrentDictionary<string, SessionInfo> _sessions = new();
    private readonly TimeSpan _lifetime;
    private readonly TimeProvider _timeProvider;

    public UserSessionService() : this(DefaultLifetime, TimeProvider.System)
    {
    }
    public UserSessionService(TimeSpan lifetime, TimeProvider timeProvider)
    {
        if (lifetime <= TimeSpan.Zero)
            throw new ArgumentOutOfRangeException(nameof(lifetime), "Время жизни сеанса должно быть больше нуля.");

        _lifetime = lifetime;
        _timeProvider = timeProvider ?? throw new ArgumentNullException(nameof(timeProvider));
    }
    public string CreateSession(int userId)
    {
        string sessionId = Guid.NewGuid().ToString("N");

        var session = new SessionInfo(userId, _timeProvider.GetUtcNow().Add(_lifetime));

        if (!_sessions.TryAdd(sessionId, session))
            throw new InvalidOperationException("Не удалось создать уникальный сеанс.");

        return sessionId;
    }
    public int? GetUserId(string? sessionId)
    {
        if (string.IsNullOrWhiteSpace(sessionId))
            return null;

        if (!_sessions.TryGetValue(sessionId, out SessionInfo? session))
            return null;

        if (session.ExpiresAt <= _timeProvider.GetUtcNow())
        {
            _sessions.TryRemove(sessionId, out _);
            return null;
        }

        return session.UserId;
    }
    public void RemoveSession(string? sessionId)
    {
        if (string.IsNullOrWhiteSpace(sessionId))
            return;

        _sessions.TryRemove(sessionId, out _);
    }
    private sealed record SessionInfo(int UserId, DateTimeOffset ExpiresAt);
}
