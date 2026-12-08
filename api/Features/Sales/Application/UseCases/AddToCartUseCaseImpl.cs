namespace api.Features.Sales.Application.UseCases;

using api.Features.Sales.Domain.Entities;
using api.Features.Sales.Domain.Exceptions;
using api.Features.Sales.Domain.Interfaces.Commands;
using api.Features.Sales.Domain.Interfaces.Results;
using api.Features.Sales.Domain.Repositories;
using api.Features.Sales.Domain.UseCases;
using api.Features.Sales.Domain.ValueObjects;

public class AddToCartUseCaseImpl : AddToCartUseCaseContract
{
    private readonly ICartRepository _cartRepository;
    private readonly IProductRepository _productRepository;

    public AddToCartUseCaseImpl(
        ICartRepository cartRepository,
        IProductRepository productRepository)
    {
        _cartRepository = cartRepository;
        _productRepository = productRepository;
    }

    public override async Task<AddToCartResult> ExecuteAsync(AddToCartCommand command, CancellationToken ct = default)
    {
        var product = await _productRepository.GetByProductIdAsync(new ProductId(command.ProductId), ct)
            ?? throw new ProductNotFoundException($"Producto con ID {command.ProductId} no encontrado.");

        if (product.Stock.Value < command.Quantity)
            throw new InsufficientStockException($"Stock insuficiente para el producto {product.Name}. Disponible: {product.Stock.Value}, solicitado: {command.Quantity}.");

        var cart = await _cartRepository.GetByUserIdAsync(command.UserId.Value.ToString(), ct)
            ?? Cart.Create(Guid.NewGuid(), command.UserId.Value.ToString());

        cart.AddItem(product, new Quantity(command.Quantity));

        if (cart.SerialId is null)
            await _cartRepository.AddAsync(cart, ct);
        else
            await _cartRepository.UpdateAsync(cart, ct);

        var item = cart.Items.LastOrDefault(i => i.ProductId == command.ProductId)
            ?? throw new InvalidOperationException("No se pudo agregar el ítem al carrito.");

        return new AddToCartResult(
            cart.SerialId?.Value ?? 0,
            item.ProductId,
            item.Quantity.Value,
            item.Subtotal.Amount
        );
    }
}
