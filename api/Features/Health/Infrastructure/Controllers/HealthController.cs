using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using api.Features.Health.Application.Contracts;
using api.Features.Health.Application.Dtos;

namespace api.Features.Health.Infrastructure.Controllers;

/// <summary>
/// Controlador de salud de la aplicación.
/// Endpoint público para verificar el estado de la base de datos.
/// </summary>
[ApiController]
[Route("api/health")]
public class HealthController : ControllerBase
{
    private readonly HealthApplicationServiceBase _healthApplicationService;

    public HealthController(HealthApplicationServiceBase healthApplicationService)
    {
        _healthApplicationService = healthApplicationService;
    }

    /// <summary>
    /// Verifica el estado de la conexión a la base de datos.
    /// </summary>
    /// <param name="ct">Token de cancelación de la operación</param>
    /// <returns>Estado de salud de la base de datos</returns>
    /// <response code="200">Estado de la base de datos (saludable o no).</response>
    /// <response code="500">Error interno del servidor al verificar la conexión.</response>
    [HttpGet]
    [ProducesResponseType(typeof(HealthResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CheckHealth(CancellationToken ct = default)
    {
        var response = await _healthApplicationService.CheckHealthAsync(ct);
        return Ok(response);
    }
}
