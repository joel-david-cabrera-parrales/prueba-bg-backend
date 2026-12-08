namespace api.Features.Sales.Application.UseCases;

using api.Features.Sales.Domain.Entities;
using api.Features.Sales.Domain.Exceptions;
using api.Features.Sales.Domain.Interfaces.Commands;
using api.Features.Sales.Domain.Interfaces.Results;
using api.Features.Sales.Domain.Repositories;
using api.Features.Sales.Domain.UseCases;
using api.Features.Sales.Domain.ValueObjects;

public class DecreaseStockUseCaseImpl : DecreaseStockUseCaseContract
{
    private readonly IProductRepository _repository;

    public DecreaseStockUseCaseImpl(IProductRepository repository) =>
        _repository = repository;

    public override async Task<DecreaseStockResult> ExecuteAsync(DecreaseStockCommand command, CancellationToken ct = default)
    {
        foreach (var item in command.Items)
        {
            var product = await _repository.GetByProductIdAsync(new ProductId(item.ProductId), ct)
                ?? throw new ProductNotFoundException($"Producto con ID {item.ProductId} no encontrado.");

            if (product.Stock.Value < item.Quantity)
                throw new InsufficientStockException($"Stock insuficiente para '{product.Name}'. Disponible: {product.Stock.Value}, solicitado: {item.Quantity}.");

            product.UpdateStock(new Quantity(product.Stock.Value - item.Quantity));
            await _repository.UpdateAsync(product, ct);
        }

        return new DecreaseStockResult { Success = true };
    }
}
