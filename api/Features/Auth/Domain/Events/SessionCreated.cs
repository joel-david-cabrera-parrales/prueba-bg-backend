using api.Features.Auth.Domain.ValueObjects;

namespace api.Features.Auth.Domain.Events;

public sealed record SessionCreated
{
    public SessionId SessionId { get; }
    public int UserId { get; }
    public DateTime OccurredAt { get; }

    public SessionCreated(SessionId sessionId, int userId)
    {
        SessionId = sessionId;
        UserId = userId;
        OccurredAt = DateTime.UtcNow;
    }
}
