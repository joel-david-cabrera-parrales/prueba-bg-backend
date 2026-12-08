namespace api.Features.Sales.Application.Contracts;

using api.Features.Sales.Domain.Interfaces.Commands;
using api.Features.Sales.Domain.Interfaces.Results;

public abstract class ISalesApplicationServiceBase
{
    public abstract Task<SeedProductsResult> SeedProductsAsync(SeedProductsCommand command, CancellationToken ct = default);
}
