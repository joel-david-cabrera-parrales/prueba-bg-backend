namespace api.Features.Sales.Infrastructure.Controllers;

using api.Features.Sales.Application.Contracts;
using api.Features.Sales.Application.Services;
using api.Features.Sales.Domain.Interfaces.Commands;
using api.Features.Sales.Domain.ValueObjects;
using api.Features.Shared.Infrastructure.Filters;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/cart")]
public class CartController : ControllerBase
{
    private readonly ICartApplicationServiceBase _cartService;

    public CartController(ICartApplicationServiceBase cartService) =>
        _cartService = cartService;

    /// <summary>
    /// Obtiene el carrito de compras del usuario autenticado.
    /// </summary>
    /// <returns>Contenido del carrito con items y total calculado.</returns>
    /// <response code="200">Carrito obtenido correctamente.</response>
    /// <response code="401">No autorizado - token de autenticación requerido.</response>
    /// <response code="404">Carrito no encontrado para el usuario.</response>
    [HttpGet]
    [TypeFilter(typeof(JwtAuthorizationFilter))]
    public async Task<IActionResult> GetCart(CancellationToken ct = default)
    {
        var command = new GetCartCommand(new UserId(Guid.Empty));
        var result = await _cartService.GetCartAsync(command, ct);
        return Ok(result);
    }

    /// <summary>
    /// Agrega un producto al carrito del usuario autenticado.
    /// </summary>
    /// <param name="command">Datos del producto a agregar (ID del producto y cantidad).</param>
    /// <returns>Resultado de la operación con el ítem agregado.</returns>
    /// <response code="200">Producto agregado al carrito correctamente.</response>
    /// <response code="400">Stock insuficiente o producto no encontrado.</response>
    /// <response code="401">No autorizado - token de autenticación requerido.</response>
    [HttpPost("items")]
    [TypeFilter(typeof(JwtAuthorizationFilter))]
    public async Task<IActionResult> AddToCart([FromBody] AddToCartCommand command, CancellationToken ct = default)
    {
        var result = await _cartService.AddToCartAsync(command, ct);
        return Ok(result);
    }

    /// <summary>
    /// Actualiza la cantidad de un producto en el carrito.
    /// </summary>
    /// <param name="command">Datos de actualización (ID del producto y nueva cantidad).</param>
    /// <returns>Resultado de la operación con el ítem actualizado.</returns>
    /// <response code="200">Cantidad actualizada correctamente.</response>
    /// <response code="400">Stock insuficiente o producto no encontrado en el carrito.</response>
    /// <response code="401">No autorizado - token de autenticación requerido.</response>
    [HttpPut("items/{productId}")]
    [TypeFilter(typeof(JwtAuthorizationFilter))]
    public async Task<IActionResult> UpdateCartItem([FromBody] UpdateCartItemCommand command, CancellationToken ct = default)
    {
        var result = await _cartService.UpdateCartItemAsync(command, ct);
        return Ok(result);
    }

    /// <summary>
    /// Elimina un producto del carrito del usuario autenticado.
    /// </summary>
    /// <param name="command">Datos del producto a eliminar (ID del producto).</param>
    /// <returns>Resultado de la operación.</returns>
    /// <response code="200">Producto eliminado del carrito correctamente.</response>
    /// <response code="401">No autorizado - token de autenticación requerido.</response>
    [HttpDelete("items")]
    [TypeFilter(typeof(JwtAuthorizationFilter))]
    public async Task<IActionResult> RemoveFromCart([FromBody] RemoveCartItemCommand command, CancellationToken ct = default)
    {
        var result = await _cartService.RemoveCartItemAsync(command, ct);
        return Ok(result);
    }

    /// <summary>
    /// Vacía completamente el carrito del usuario autenticado.
    /// </summary>
    /// <returns>Resultado de la operación.</returns>
    /// <response code="200">Carrito vaciado correctamente.</response>
    /// <response code="401">No autorizado - token de autenticación requerido.</response>
    [HttpDelete]
    [TypeFilter(typeof(JwtAuthorizationFilter))]
    public async Task<IActionResult> ClearCart(CancellationToken ct = default)
    {
        var command = new ClearCartCommand(new UserId(Guid.Empty));
        var result = await _cartService.ClearCartAsync(command, ct);
        return Ok(result);
    }
}
