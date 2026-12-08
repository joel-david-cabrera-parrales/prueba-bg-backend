using System.ComponentModel.DataAnnotations;

namespace api.Features.Auth.Application.Dtos;

public sealed record RefreshTokenRequest
{
    [Required(ErrorMessage = "El refresh token es obligatorio.")]
    public string RefreshToken { get; init; } = string.Empty;
}
