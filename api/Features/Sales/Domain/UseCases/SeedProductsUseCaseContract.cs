namespace api.Features.Sales.Domain.UseCases;

using api.Features.Sales.Domain.Interfaces;

public abstract class SeedProductsUseCaseContract
{
    public abstract Task<SeedProductsResult> ExecuteAsync(SeedProductsCommand command, CancellationToken ct = default);
}
