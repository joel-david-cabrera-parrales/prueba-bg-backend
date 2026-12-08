namespace api.Features.Sales.Domain.UseCases;

using api.Features.Sales.Domain.Interfaces.Commands;
using api.Features.Sales.Domain.Interfaces.Results;

public abstract class ClearCartUseCaseContract
{
    public abstract Task<ClearCartResult> ExecuteAsync(ClearCartCommand command, CancellationToken ct = default);
}
