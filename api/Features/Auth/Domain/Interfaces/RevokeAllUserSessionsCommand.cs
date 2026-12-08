using api.Features.Auth.Domain.ValueObjects;

namespace api.Features.Auth.Domain.Interfaces;

public record RevokeAllUserSessionsCommand
{
    public UserId UserId { get; init; } = UserId.Create(Guid.Empty);
}
