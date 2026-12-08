namespace api.Features.Sales.Infrastructure.Controllers;

using System.Security.Claims;
using api.Features.Sales.Application.Contracts;
using api.Features.Sales.Domain.Interfaces.Commands;
using api.Features.Sales.Domain.ValueObjects;
using api.Features.Shared.Infrastructure.Filters;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/orders")]
public class OrdersController : ControllerBase
{
    private readonly IOrderApplicationServiceBase _orderService;

    public OrdersController(IOrderApplicationServiceBase orderService) =>
        _orderService = orderService;

    /// <summary>
    /// Finaliza la compra y genera una orden a partir del carrito del usuario autenticado.
    /// </summary>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>Orden creada con sus totales y descuento aplicado.</returns>
    /// <response code="201">Orden creada exitosamente.</response>
    /// <response code="400">Carrito vacío o solicitud inválida.</response>
    /// <response code="401">No autorizado - token de autenticación requerido.</response>
    /// <response code="409">Stock insuficiente.</response>
    [HttpPost]
    [TypeFilter(typeof(JwtAuthorizationFilter))]
    public async Task<IActionResult> CreateOrder(CancellationToken ct = default)
    {
        var command = new CreateOrderCommand
        {
            UserId = GetCurrentUserId(),
            Items = Array.Empty<CreateOrderItemCommand>()
        };
        var result = await _orderService.CreateOrderAsync(command, ct);
        return StatusCode(StatusCodes.Status201Created, result);
    }

    /// <summary>
    /// Obtiene el historial de compras del usuario autenticado.
    /// </summary>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>Lista de órdenes realizadas por el usuario.</returns>
    /// <response code="200">Lista de órdenes obtenida correctamente.</response>
    /// <response code="401">No autorizado - token de autenticación requerido.</response>
    [HttpGet]
    [TypeFilter(typeof(JwtAuthorizationFilter))]
    public async Task<IActionResult> GetOrders(CancellationToken ct = default)
    {
        var result = await _orderService.GetOrdersAsync(new GetOrdersCommand(GetCurrentUserId()), ct);
        return Ok(result);
    }

    /// <summary>
    /// Obtiene el detalle de una orden específica por su identificador.
    /// </summary>
    /// <param name="serialId">Identificador secuencial de la orden (entero).</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>Detalle de la orden con sus ítems.</returns>
    /// <response code="200">Detalle de la orden obtenido.</response>
    /// <response code="404">Orden no encontrada.</response>
    /// <response code="401">No autorizado - token de autenticación requerido.</response>
    [HttpGet("{serialId:int}")]
    [TypeFilter(typeof(JwtAuthorizationFilter))]
    public async Task<IActionResult> GetOrderById(int serialId, CancellationToken ct = default)
    {
        var result = await _orderService.GetOrderByIdAsync(new GetOrderByIdCommand(GetCurrentUserId(), serialId), ct);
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
