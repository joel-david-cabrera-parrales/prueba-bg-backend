namespace api.Features.Auth.Application.Dtos;

/// <summary>
/// Solicitud para revocar todas las sesiones de un usuario.
/// El UserId NO viene del body; se extrae del token JWT del usuario autenticado
/// en el controlador (claim NameIdentifier).
/// </summary>
public sealed record RevokeAllRequest
{
    public string? Reason { get; init; }
}
