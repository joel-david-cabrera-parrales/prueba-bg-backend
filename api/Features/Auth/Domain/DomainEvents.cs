using api.Features.Auth.Domain.Events;

namespace api.Features.Auth.Domain;

public static class DomainEvents
{
    public static event Action<SessionCreated>? SessionCreated;
    public static event Action<SessionRevoked>? SessionRevoked;
    public static event Action<SessionExpired>? SessionExpired;

    public static void Raise(SessionCreated @event) => SessionCreated?.Invoke(@event);
    public static void Raise(SessionRevoked @event) => SessionRevoked?.Invoke(@event);
    public static void Raise(SessionExpired @event) => SessionExpired?.Invoke(@event);
}
