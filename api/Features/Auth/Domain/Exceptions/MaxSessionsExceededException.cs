using api.Features.Auth.Domain.ValueObjects;

namespace api.Features.Auth.Domain.Exceptions;

public sealed class MaxSessionsExceededException : DomainException
{
    public MaxSessionsExceededException(UserId userId, int maxSessions)
        : base($"El usuario '{userId}' ha alcanzado el máximo de {maxSessions} sesiones activas permitidas.")
    {
        UserId = userId;
        MaxSessions = maxSessions;
    }

    public MaxSessionsExceededException(string message) : base(message)
    {
    }

    public UserId? UserId { get; }
    public int MaxSessions { get; }
}
