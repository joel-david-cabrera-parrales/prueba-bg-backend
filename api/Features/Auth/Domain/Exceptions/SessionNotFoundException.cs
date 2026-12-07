using api.Features.Auth.Domain.ValueObjects;

namespace api.Features.Auth.Domain.Exceptions;

public sealed class SessionNotFoundException : DomainException
{
    public SessionNotFoundException(SessionId sessionId)
        : base($"No se encontró la sesión con ID '{sessionId}'.")
    {
        SessionId = sessionId;
    }

    public SessionNotFoundException(string message) : base(message)
    {
    }

    public SessionId? SessionId { get; }
}
