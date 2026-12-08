namespace api.Features.Sales.Domain.UseCases;

using api.Features.Sales.Domain.Interfaces.Commands;
using api.Features.Sales.Domain.Interfaces.Results;

public abstract class DecreaseStockUseCaseContract
{
    public abstract Task<DecreaseStockResult> ExecuteAsync(DecreaseStockCommand command, CancellationToken ct = default);
}
