namespace api.Features.Sales.Application.Services;

using api.Features.Sales.Domain.Interfaces;

public abstract class ISalesApplicationServiceBase
{
    public abstract Task<SeedProductsResult> SeedProductsAsync(SeedProductsCommand command, CancellationToken ct = default);
}
