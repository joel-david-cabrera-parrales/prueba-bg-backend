using api.Features.Auth.Domain.ValueObjects;

namespace api.Features.Auth.Domain.Interfaces;

public record RevokeSessionCommand
{
    public required SessionId SessionId { get; init; }
    public string? Reason { get; init; }
}
