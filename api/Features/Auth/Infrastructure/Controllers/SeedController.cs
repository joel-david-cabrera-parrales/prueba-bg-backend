using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using api.Features.Shared.Application.Contracts;
using api.Features.Shared.Infrastructure.Responses;

namespace api.Features.Auth.Infrastructure.Controllers;

/// <summary>
/// Controlador para sembrar usuarios semilla en la base de datos.
/// Solo para desarrollo y pruebas.
/// </summary>
[ApiController]
[Route("api/seed")]
public class SeedController : ControllerBase
{
    private readonly SeedApplicationServiceBase _seedApplicationService;

    public SeedController(SeedApplicationServiceBase seedApplicationService)
    {
        _seedApplicationService = seedApplicationService;
    }

    /// <summary>
    /// Siembra los 3 usuarios semilla en la base de datos.
    /// Es idempotente: si un usuario ya existe, no se duplica.
    /// </summary>
    /// <param name="ct">Token de cancelación de la operación</param>
    /// <returns>Resultado de la siembra con los usuarios procesados</returns>
    /// <response code="200">Usuarios sembrados o ya existentes.</response>
    /// <response code="500">Error interno del servidor.</response>
    [HttpPost("usuarios")]
    [ProducesResponseType(typeof(object), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiError), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> SeedUsers(CancellationToken ct = default)
    {
        var resultados = await _seedApplicationService.EjecutarSeedAsync(ct);
        return Ok(resultados);
    }
}
