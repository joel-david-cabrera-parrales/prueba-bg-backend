using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using api.Features.Auth.Application.Contracts;
using api.Features.Auth.Application.Dtos;
using api.Features.Shared.Infrastructure.Filters;
using api.Features.Shared.Infrastructure.Responses;

namespace api.Features.Auth.Infrastructure.Controllers;

/// <summary>
/// Controlador de autenticación y gestión de sesiones.
/// Los endpoints de login y refresh son públicos; revoke y revoke-all requieren autenticación JWT.
/// </summary>
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly AuthApplicationServiceBase _authService;

    public AuthController(AuthApplicationServiceBase authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Autentica un usuario y devuelve access token y refresh token.
    /// </summary>
    /// <param name="request">Credenciales de inicio de sesión (correo y contraseña)</param>
    /// <param name="ct">Token de cancelación de la operación</param>
    /// <returns>Access token, refresh token, fecha de expiración, tipo de token y ID de usuario</returns>
    /// <response code="200">Autenticación exitosa. Devuelve los tokens y datos de la sesión.</response>
    /// <response code="400">Credenciales inválidas o solicitud malformada.</response>
    /// <response code="401">Credenciales incorrectas o usuario inactivo.</response>
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, CancellationToken ct = default)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var response = await _authService.LoginAsync(request.Email, request.Password, ct);
        return Ok(response);
    }

    /// <summary>
    /// Renueva el access token usando un refresh token válido.
    /// </summary>
    /// <param name="request">Refresh token válido para obtener nuevos tokens</param>
    /// <param name="ct">Token de cancelación de la operación</param>
    /// <returns>Nuevo access token, refresh token, fecha de expiración, tipo de token y ID de usuario</returns>
    /// <response code="200">Token renovado exitosamente.</response>
    /// <response code="400">Refresh token inválido o solicitud malformada.</response>
    /// <response code="401">Refresh token expirado o no encontrado.</response>
    [HttpPost("refresh")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(AuthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequest request, CancellationToken ct = default)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var response = await _authService.RefreshAsync(Guid.Empty, request.RefreshToken, ct);
        return Ok(response);
    }

    /// <summary>
    /// Revoca una sesión individual.
    /// </summary>
    /// <param name="request">Identificador de la sesión a revocar</param>
    /// <param name="ct">Token de cancelación de la operación</param>
    /// <returns>Sin contenido si la sesión se revocó correctamente</returns>
    /// <response code="204">Sesión revocada correctamente.</response>
    /// <response code="400">Solicitud malformada.</response>
    /// <response code="401">Token de autenticación inválido o ausente.</response>
    /// <response code="404">Sesión no encontrada.</response>
    [HttpPost("revoke")]
    [TypeFilter(typeof(JwtAuthorizationFilter))]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Revoke([FromBody] RevokeSessionRequest request, CancellationToken ct = default)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var userId = GetUserIdFromToken();
        await _authService.RevokeAsync(userId, request.SessionId, ct);
        return NoContent();
    }

    /// <summary>
    /// Revoca todas las sesiones activas del usuario autenticado.
    /// El userId se extrae del token JWT, no del cuerpo de la petición.
    /// </summary>
    /// <param name="request">Motivo opcional de la revocación</param>
    /// <param name="ct">Token de cancelación de la operación</param>
    /// <returns>Sin contenido si las sesiones se revocaron correctamente</returns>
    /// <response code="204">Todas las sesiones revocadas correctamente.</response>
    /// <response code="400">Solicitud malformada.</response>
    /// <response code="401">Token de autenticación inválido o ausente.</response>
    [HttpPost("revoke-all")]
    [TypeFilter(typeof(JwtAuthorizationFilter))]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> RevokeAll([FromBody] RevokeAllRequest? request = null, CancellationToken ct = default)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var userId = GetUserIdFromToken();
        await _authService.RevokeAllAsync(userId, ct);
        return NoContent();
    }

    /// <summary>
    /// Extrae el ID de usuario del token JWT autenticado.
    /// </summary>
    private Guid GetUserIdFromToken()
    {
        var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (userIdClaim == null || !Guid.TryParse(userIdClaim, out var userId))
            throw new UnauthorizedAccessException("No se pudo obtener el ID de usuario del token.");

        return userId;
    }
}
