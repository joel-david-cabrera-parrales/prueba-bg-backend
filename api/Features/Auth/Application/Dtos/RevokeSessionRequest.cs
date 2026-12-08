using System.ComponentModel.DataAnnotations;

namespace api.Features.Auth.Application.Dtos;

public sealed record RevokeSessionRequest
{
    [Required(ErrorMessage = "El ID de sesión es obligatorio.")]
    public Guid SessionId { get; init; }
}
