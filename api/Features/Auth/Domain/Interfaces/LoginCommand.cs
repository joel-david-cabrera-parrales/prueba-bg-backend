using api.Features.Auth.Domain.ValueObjects;

namespace api.Features.Auth.Domain.Interfaces;

public record LoginCommand
{
    public Email Email { get; init; } = Email.Create(string.Empty);
    public string Password { get; init; } = string.Empty;
}
