namespace api.Features.Sales.Domain.UseCases;

using api.Features.Sales.Domain.Interfaces.Commands;
using api.Features.Sales.Domain.Interfaces.Results;

public abstract class RemoveCartItemUseCaseContract
{
    public abstract Task<RemoveCartItemResult> ExecuteAsync(RemoveCartItemCommand command, CancellationToken ct = default);
}
