using api.Features.Auth.Domain.ValueObjects;

namespace api.Features.Auth.Domain.Events;

public sealed record SessionRevoked
{
    public SessionId SessionId { get; }
    public int UserId { get; }
    public DateTime OccurredAt { get; }

    public SessionRevoked(SessionId sessionId, int userId)
    {
        SessionId = sessionId;
        UserId = userId;
        OccurredAt = DateTime.UtcNow;
    }
}
