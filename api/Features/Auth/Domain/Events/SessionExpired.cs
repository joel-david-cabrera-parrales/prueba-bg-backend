using api.Features.Auth.Domain.ValueObjects;

namespace api.Features.Auth.Domain.Events;

public sealed record SessionExpired
{
    public SessionId SessionId { get; }
    public UserId UserId { get; }
    public DateTime ExpiredAt { get; }
    public DateTime OccurredAt { get; }

    public SessionExpired(SessionId sessionId, UserId userId, DateTime expiredAt)
    {
        SessionId = sessionId;
        UserId = userId;
        ExpiredAt = expiredAt;
        OccurredAt = DateTime.UtcNow;
    }
}
