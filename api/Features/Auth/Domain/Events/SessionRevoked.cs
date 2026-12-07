using api.Features.Auth.Domain.ValueObjects;

namespace api.Features.Auth.Domain.Events;

public sealed record SessionRevoked
{
    public SessionId SessionId { get; }
    public UserId UserId { get; }
    public DateTime OccurredAt { get; }

    public SessionRevoked(SessionId sessionId, UserId userId)
    {
        SessionId = sessionId;
        UserId = userId;
        OccurredAt = DateTime.UtcNow;
    }
}
