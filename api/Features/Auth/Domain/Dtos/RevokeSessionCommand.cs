namespace api.Features.Auth.Domain.Dtos;

public sealed record RevokeSessionCommand
{
    public Guid SessionId { get; init; }
}
