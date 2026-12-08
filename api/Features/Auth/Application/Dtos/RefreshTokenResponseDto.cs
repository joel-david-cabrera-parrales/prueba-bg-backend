using api.Features.Auth.Domain.ValueObjects;

namespace api.Features.Auth.Application.Dtos;

public sealed record RefreshTokenResponseDto : AuthResponseDto
{
    public Guid UserId { get; init; }
}
