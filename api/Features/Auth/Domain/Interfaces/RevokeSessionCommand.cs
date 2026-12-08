using api.Features.Auth.Domain.ValueObjects;

namespace api.Features.Auth.Domain.Interfaces;

public record RevokeSessionCommand
{
    public SessionId SessionId { get; init; } = SessionId.Create(Guid.Empty);
    public string? Reason { get; init; }
}
