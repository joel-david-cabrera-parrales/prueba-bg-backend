namespace api.Features.Sales.Application.Contracts;

using api.Features.Sales.Domain.Interfaces.Commands;
using api.Features.Sales.Domain.Interfaces.Results;

public abstract class IProductApplicationServiceBase
{
    public abstract Task<PagedResult<GetProductsResult>> GetProductsAsync(GetProductsCommand command, CancellationToken ct = default);
    public abstract Task<GetProductByIdResult> GetProductByIdAsync(GetProductByIdCommand command, CancellationToken ct = default);
}
