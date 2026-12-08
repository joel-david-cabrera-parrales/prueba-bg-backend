namespace api.Features.Auth.Application.Dtos;

public sealed record RefreshTokenRequest
{
    public string RefreshToken { get; init; } = string.Empty;
}
