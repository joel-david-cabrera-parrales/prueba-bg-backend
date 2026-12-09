namespace api.Features.Sales.Infrastructure.Controllers;

using System.Security.Claims;
using api.Features.Sales.Application.Contracts;
using api.Features.Sales.Domain.Interfaces.Commands;
using api.Features.Sales.Domain.ValueObjects;
using api.Features.Shared.Infrastructure.Filters;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/products")]
public class ProductsController : ControllerBase
{
    private readonly IProductApplicationServiceBase _productService;

    public ProductsController(IProductApplicationServiceBase productService) =>
        _productService = productService;

    /// <summary>
    /// Obtiene la lista de productos con filtros opcionales y paginación.
    /// </summary>
    /// <param name="nombre">Filtrar por nombre del producto (opcional).</param>
    /// <param name="codigo">Filtrar por código del producto (opcional).</param>
    /// <param name="categoria">Filtrar por categoría del producto (opcional).</param>
    /// <param name="page">Número de página (1-based). Por defecto 1.</param>
    /// <param name="pageSize">Tamaño de página. Por defecto 10, máximo 50.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>Lista paginada de productos disponibles.</returns>
    /// <response code="200">Lista de productos obtenida correctamente.</response>
    /// <response code="401">No autorizado - token de autenticación requerido.</response>
    [HttpGet]
    [TypeFilter(typeof(JwtAuthorizationFilter))]
    public async Task<IActionResult> GetProducts(
        [FromQuery] string? nombre,
        [FromQuery] string? codigo,
        [FromQuery] string? categoria,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        CancellationToken ct = default)
    {
        var command = new GetProductsCommand(GetCurrentUserId(), nombre, codigo, categoria, page, pageSize);
        var result = await _productService.GetProductsAsync(command, ct);
        return Ok(result);
    }

    /// <summary>
    /// Obtiene el detalle de un producto por su identificador.
    /// </summary>
    /// <param name="productId">Identificador único del producto (UUID).</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>Detalle del producto solicitado.</returns>
    /// <response code="200">Producto encontrado.</response>
    /// <response code="404">Producto no encontrado.</response>
    /// <response code="401">No autorizado - token de autenticación requerido.</response>
    [HttpGet("{productId:guid}")]
    [TypeFilter(typeof(JwtAuthorizationFilter))]
    public async Task<IActionResult> GetProductById(Guid productId, CancellationToken ct = default)
    {
        var command = new GetProductByIdCommand(GetCurrentUserId(), productId);
        var result = await _productService.GetProductByIdAsync(command, ct);
        return Ok(result);
    }

    private UserId GetCurrentUserId()
    {
        var value = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (!Guid.TryParse(value, out var userId))
            throw new UnauthorizedAccessException("No se pudo obtener el usuario autenticado.");
        return new UserId(userId);
    }
}
