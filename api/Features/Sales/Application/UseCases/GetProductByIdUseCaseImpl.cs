namespace api.Features.Sales.Application.UseCases;

using api.Features.Sales.Domain.Entities;
using api.Features.Sales.Domain.Exceptions;
using api.Features.Sales.Domain.Interfaces.Commands;
using api.Features.Sales.Domain.Interfaces.Results;
using api.Features.Sales.Domain.Repositories;
using api.Features.Sales.Domain.UseCases;
using api.Features.Sales.Domain.ValueObjects;

public class GetProductByIdUseCaseImpl : GetProductByIdUseCaseContract
{
    private readonly IProductRepository _repository;

    public GetProductByIdUseCaseImpl(IProductRepository repository) =>
        _repository = repository;

    public override async Task<GetProductByIdResult> ExecuteAsync(GetProductByIdCommand command, CancellationToken ct = default)
    {
        var product = await _repository.GetByProductIdAsync(new ProductId(command.ProductId), ct)
            ?? throw new ProductNotFoundException($"Producto con ID {command.ProductId} no encontrado.");

        return new GetProductByIdResult(
            product.SerialId?.Value ?? 0,
            product.Id.Value,
            product.Sku.Value,
            product.Code,
            product.Name,
            product.Category,
            product.Price.Amount,
            product.Stock.Value,
            product.Foto.Value,
            product.IsActive
        );
    }
}
