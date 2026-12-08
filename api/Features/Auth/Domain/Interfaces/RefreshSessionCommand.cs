using api.Features.Auth.Domain.ValueObjects;

namespace api.Features.Auth.Domain.Interfaces;

public record RefreshSessionCommand
{
    public required RefreshToken RefreshToken { get; init; }
}
