namespace api.Features.Sales.Application.UseCases;

using api.Features.Sales.Domain.Entities;
using api.Features.Sales.Domain.Exceptions;
using api.Features.Sales.Domain.Interfaces.Commands;
using api.Features.Sales.Domain.Interfaces.Results;
using api.Features.Sales.Domain.Repositories;
using api.Features.Sales.Domain.UseCases;
using api.Features.Sales.Domain.ValueObjects;

public class ValidateStockUseCaseImpl : ValidateStockUseCaseContract
{
    private readonly IProductRepository _repository;

    public ValidateStockUseCaseImpl(IProductRepository repository) =>
        _repository = repository;

    public override async Task<ValidateStockResult> ExecuteAsync(ValidateStockCommand command, CancellationToken ct = default)
    {
        var errors = new List<string>();

        foreach (var item in command.Items)
        {
            var product = await _repository.GetByProductIdAsync(new ProductId(item.ProductId), ct);
            if (product is null)
            {
                errors.Add($"Producto con ID {item.ProductId} no encontrado.");
                continue;
            }

            if (product.Stock.Value < item.Quantity)
                errors.Add($"Stock insuficiente para '{product.Name}'. Disponible: {product.Stock.Value}, solicitado: {item.Quantity}.");
        }

        if (errors.Any())
            throw new InsufficientStockException(string.Join(" ", errors));

        return new ValidateStockResult
        {
            IsValid = true,
            Errors = errors
        };
    }
}
