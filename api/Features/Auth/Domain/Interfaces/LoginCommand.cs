using api.Features.Auth.Domain.ValueObjects;

namespace api.Features.Auth.Domain.Interfaces;

public record LoginCommand
{
    public required Email Email { get; init; }
    public string Password { get; init; } = string.Empty;
}
