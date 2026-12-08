namespace api.Features.Sales.Infrastructure.Controllers;

using System.Security.Claims;
using api.Features.Sales.Application.Contracts;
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
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>Contenido del carrito con items y total calculado.</returns>
    /// <response code="200">Carrito obtenido correctamente.</response>
    /// <response code="401">No autorizado - token de autenticación requerido.</response>
    [HttpGet]
    [TypeFilter(typeof(JwtAuthorizationFilter))]
    public async Task<IActionResult> GetCart(CancellationToken ct = default)
    {
        var result = await _cartService.GetCartAsync(new GetCartCommand(GetCurrentUserId()), ct);
        return Ok(result);
    }

    /// <summary>
    /// Agrega un producto al carrito del usuario autenticado.
    /// </summary>
    /// <param name="request">Datos del producto a agregar.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>Resultado de la operación con el ítem agregado.</returns>
    /// <response code="200">Producto agregado al carrito correctamente.</response>
    /// <response code="400">Solicitud inválida.</response>
    /// <response code="401">No autorizado - token de autenticación requerido.</response>
    /// <response code="404">Producto no encontrado.</response>
    /// <response code="409">Stock insuficiente.</response>
    [HttpPost("items")]
    [TypeFilter(typeof(JwtAuthorizationFilter))]
    public async Task<IActionResult> AddToCart([FromBody] AddCartItemRequest request, CancellationToken ct = default)
    {
        var command = new AddToCartCommand(GetCurrentUserId(), request.ProductId, request.Quantity);
        var result = await _cartService.AddToCartAsync(command, ct);
        return Ok(result);
    }

    /// <summary>
    /// Actualiza la cantidad de un producto en el carrito.
    /// </summary>
    /// <param name="productId">ID del producto en el carrito.</param>
    /// <param name="request">Nueva cantidad.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>Resultado de la operación con el ítem actualizado.</returns>
    /// <response code="200">Cantidad actualizada correctamente.</response>
    /// <response code="400">Solicitud inválida.</response>
    /// <response code="401">No autorizado - token de autenticación requerido.</response>
    /// <response code="404">Producto o carrito no encontrado.</response>
    /// <response code="409">Stock insuficiente.</response>
    [HttpPut("items/{productId:guid}")]
    [TypeFilter(typeof(JwtAuthorizationFilter))]
    public async Task<IActionResult> UpdateCartItem(Guid productId, [FromBody] UpdateCartItemRequest request, CancellationToken ct = default)
    {
        var command = new UpdateCartItemCommand(GetCurrentUserId(), productId, request.Quantity);
        var result = await _cartService.UpdateCartItemAsync(command, ct);
        return Ok(result);
    }

    /// <summary>
    /// Elimina un producto del carrito del usuario autenticado.
    /// </summary>
    /// <param name="productId">ID del producto a eliminar.</param>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>Resultado de la operación.</returns>
    /// <response code="200">Producto eliminado del carrito correctamente.</response>
    /// <response code="401">No autorizado - token de autenticación requerido.</response>
    /// <response code="404">Carrito o producto no encontrado.</response>
    [HttpDelete("items/{productId:guid}")]
    [TypeFilter(typeof(JwtAuthorizationFilter))]
    public async Task<IActionResult> RemoveFromCart(Guid productId, CancellationToken ct = default)
    {
        var command = new RemoveCartItemCommand(GetCurrentUserId(), productId);
        var result = await _cartService.RemoveCartItemAsync(command, ct);
        return Ok(result);
    }

    /// <summary>
    /// Vacía completamente el carrito del usuario autenticado.
    /// </summary>
    /// <param name="ct">Token de cancelación.</param>
    /// <returns>Resultado de la operación.</returns>
    /// <response code="200">Carrito vaciado correctamente.</response>
    /// <response code="401">No autorizado - token de autenticación requerido.</response>
    [HttpDelete]
    [TypeFilter(typeof(JwtAuthorizationFilter))]
    public async Task<IActionResult> ClearCart(CancellationToken ct = default)
    {
        var result = await _cartService.ClearCartAsync(new ClearCartCommand(GetCurrentUserId()), ct);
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

public sealed record AddCartItemRequest(Guid ProductId, int Quantity);
public sealed record UpdateCartItemRequest(int Quantity);
