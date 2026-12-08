namespace api.Features.Shared.Domain.Interfaces;

public sealed record SeedUserCommand
{
    public required string Nombre { get; init; }
    public required string Apellido { get; init; }
    public required string Email { get; init; }
    public required string Password { get; init; }
}