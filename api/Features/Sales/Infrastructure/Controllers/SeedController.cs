namespace api.Features.Sales.Infrastructure.Controllers;

using api.Features.Sales.Application.Contracts;
using api.Features.Sales.Application.Services;
using api.Features.Sales.Domain.Interfaces.Commands;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/seed")]
public class SeedController : ControllerBase
{
    private readonly ISalesApplicationServiceBase _seedService;

    public SeedController(ISalesApplicationServiceBase seedService) =>
        _seedService = seedService;

    /// <summary>
    /// Crea productos de prueba (semilla) en la base de datos.
    /// </summary>
    /// <remarks>
    /// Este endpoint es público y no requiere autenticación.
    /// Crea 20 productos con datos de ejemplo para probar la API.
    /// </remarks>
    /// <returns>Resultado de la operación con los SKUs creados.</returns>
    /// <response code="200">Productos creados exitosamente.</response>
    [HttpPost("productos")]
    public async Task<IActionResult> SeedProducts(CancellationToken ct = default)
    {
        var result = await _seedService.SeedProductsAsync(new SeedProductsCommand(), ct);
        return Ok(result);
    }
}
