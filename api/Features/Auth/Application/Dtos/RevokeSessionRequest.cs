namespace api.Features.Auth.Application.Dtos;

public sealed record RevokeSessionRequest
{
    public Guid SessionId { get; init; }
}
