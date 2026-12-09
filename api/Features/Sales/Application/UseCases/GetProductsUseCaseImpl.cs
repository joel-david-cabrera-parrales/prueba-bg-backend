namespace api.Features.Sales.Application.UseCases;

using api.Features.Sales.Domain.Interfaces.Commands;
using api.Features.Sales.Domain.Interfaces.Results;
using api.Features.Sales.Domain.Repositories;
using api.Features.Sales.Domain.UseCases;

public class GetProductsUseCaseImpl : GetProductsUseCaseContract
{
    private readonly IProductRepository _repository;

    public GetProductsUseCaseImpl(IProductRepository repository) =>
        _repository = repository;

    public override async Task<PagedResult<GetProductsResult>> ExecuteAsync(GetProductsCommand command, CancellationToken ct = default)
    {
        var page = command.Page < 1 ? 1 : command.Page;
        var pageSize = command.PageSize switch
        {
            < 1 => 10,
            > 50 => 50,
            _ => command.PageSize
        };

        var (products, totalCount) = await _repository.GetPagedAsync(
            command.Name,
            command.Code,
            command.Category,
            page,
            pageSize,
            ct);

        var items = products.Select(p => new GetProductsResult(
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

        var totalPages = (int)Math.Ceiling(totalCount / (double)pageSize);
        return new PagedResult<GetProductsResult>(items, totalCount, page, pageSize, totalPages);
    }
}
