namespace api.Features.Auth.Domain.Interfaces;

public sealed record SeedUserCommand
{
    public string Nombre { get; init; } = string.Empty;
    public string Apellido { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
}
