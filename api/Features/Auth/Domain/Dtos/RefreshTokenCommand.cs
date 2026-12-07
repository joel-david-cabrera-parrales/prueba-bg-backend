namespace api.Features.Auth.Domain.Dtos;

public sealed record RefreshTokenCommand
{
    public string RefreshToken { get; init; } = string.Empty;
}
