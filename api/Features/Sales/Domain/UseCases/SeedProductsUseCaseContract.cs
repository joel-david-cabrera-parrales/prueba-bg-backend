namespace api.Features.Sales.Domain.UseCases;

using api.Features.Sales.Domain.Interfaces.Commands;
using api.Features.Sales.Domain.Interfaces.Results;

public abstract class SeedProductsUseCaseContract
{
    public abstract Task<SeedProductsResult> ExecuteAsync(SeedProductsCommand command, CancellationToken ct = default);
}
