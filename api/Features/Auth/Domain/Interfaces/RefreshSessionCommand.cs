using api.Features.Auth.Domain.ValueObjects;

namespace api.Features.Auth.Domain.Interfaces;

public record RefreshSessionCommand
{
    public RefreshToken RefreshToken { get; init; } = RefreshToken.Create(string.Empty);
}
