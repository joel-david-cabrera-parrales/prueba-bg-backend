namespace api.Features.Sales.Infrastructure.Controllers;

using api.Features.Sales.Application.Contracts;
using api.Features.Sales.Application.Services;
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
    /// Finaliza la compra y genera una orden a partir del carrito del usuario.
    /// </summary>
    /// <param name="command">Datos de la orden con los ítems a comprar.</param>
    /// <returns>Orden creada con sus totales y descuento aplicado.</returns>
    /// <response code="201">Orden creada exitosamente.</response>
    /// <response code="400">Stock insuficiente o carrito vacío.</response>
    /// <response code="401">No autorizado - token de autenticación requerido.</response>
    [HttpPost]
    [TypeFilter(typeof(JwtAuthorizationFilter))]
    public async Task<IActionResult> CreateOrder([FromBody] CreateOrderCommand command, CancellationToken ct = default)
    {
        var result = await _orderService.CreateOrderAsync(command, ct);
        return Ok(result);
    }

    /// <summary>
    /// Obtiene el historial de compras del usuario autenticado.
    /// </summary>
    /// <returns>Lista de órdenes realizadas por el usuario.</returns>
    /// <response code="200">Lista de órdenes obtenida correctamente.</response>
    /// <response code="401">No autorizado - token de autenticación requerido.</response>
    [HttpGet]
    [TypeFilter(typeof(JwtAuthorizationFilter))]
    public async Task<IActionResult> GetOrders(CancellationToken ct = default)
    {
        var command = new GetOrdersCommand(new UserId(Guid.Empty));
        var result = await _orderService.GetOrdersAsync(command, ct);
        return Ok(result);
    }

    /// <summary>
    /// Obtiene el detalle de una orden específica por su identificador.
    /// </summary>
    /// <param name="serialId">Identificador secuencial de la orden (entero).</param>
    /// <returns>Detalle de la orden con sus ítems.</returns>
    /// <response code="200">Detalle de la orden obtenido.</response>
    /// <response code="404">Orden no encontrada.</response>
    /// <response code="401">No autorizado - token de autenticación requerido.</response>
    [HttpGet("{serialId}")]
    [TypeFilter(typeof(JwtAuthorizationFilter))]
    public async Task<IActionResult> GetOrderById(int serialId, CancellationToken ct = default)
    {
        var command = new GetOrderByIdCommand(serialId);
        var result = await _orderService.GetOrderByIdAsync(command, ct);
        return Ok(result);
    }
}
