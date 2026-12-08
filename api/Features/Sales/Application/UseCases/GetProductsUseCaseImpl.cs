namespace api.Features.Sales.Application.UseCases;

using api.Features.Sales.Domain.Entities;
using api.Features.Sales.Domain.Interfaces.Commands;
using api.Features.Sales.Domain.Interfaces.Results;
using api.Features.Sales.Domain.Repositories;
using api.Features.Sales.Domain.UseCases;
using api.Features.Sales.Domain.ValueObjects;

public class GetProductsUseCaseImpl : GetProductsUseCaseContract
{
    private readonly IProductRepository _repository;

    public GetProductsUseCaseImpl(IProductRepository repository) =>
        _repository = repository;

    public override async Task<GetProductsResult> ExecuteAsync(GetProductsCommand command, CancellationToken ct = default)
    {
        var products = await _repository.GetAllAsync(ct);

        var filtered = products.Where(p =>
            (string.IsNullOrWhiteSpace(command.Name) || p.Name.Contains(command.Name, StringComparison.OrdinalIgnoreCase)) &&
            (string.IsNullOrWhiteSpace(command.Code) || p.Code.Equals(command.Code, StringComparison.OrdinalIgnoreCase)) &&
            (string.IsNullOrWhiteSpace(command.Category) || p.Category.Equals(command.Category, StringComparison.OrdinalIgnoreCase))
        );

        var resultList = filtered.Select(p => new GetProductsResult(
            p.SerialId?.Value ?? 0,
            p.Id.Value,
            p.Sku.Value,
            p.Code,
            p.Name,
            p.Category,
            p.Price.Amount,
            p.Stock.Value,
            p.Foto.Value,
            p.IsActive
        )).ToList();

        return resultList.FirstOrDefault() ?? new GetProductsResult(0, Guid.Empty, string.Empty, string.Empty, string.Empty, string.Empty, 0, 0, string.Empty, false);
    }
}
