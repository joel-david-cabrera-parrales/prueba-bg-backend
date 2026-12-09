namespace api.Features.Sales.Domain.UseCases;

using api.Features.Sales.Domain.Interfaces.Commands;
using api.Features.Sales.Domain.Interfaces.Results;

public abstract class GetProductsUseCaseContract
{
    public abstract Task<PagedResult<GetProductsResult>> ExecuteAsync(GetProductsCommand command, CancellationToken ct = default);
}
