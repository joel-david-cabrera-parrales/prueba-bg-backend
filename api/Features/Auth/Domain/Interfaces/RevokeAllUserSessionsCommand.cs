using api.Features.Auth.Domain.ValueObjects;

namespace api.Features.Auth.Domain.Interfaces;

public record RevokeAllUserSessionsCommand
{
    public required UserId UserId { get; init; }
}
