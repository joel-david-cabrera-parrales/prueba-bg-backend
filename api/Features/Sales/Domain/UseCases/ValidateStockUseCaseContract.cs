namespace api.Features.Sales.Domain.UseCases;

using api.Features.Sales.Domain.Interfaces.Commands;
using api.Features.Sales.Domain.Interfaces.Results;

public abstract class ValidateStockUseCaseContract
{
    public abstract Task<ValidateStockResult> ExecuteAsync(ValidateStockCommand command, CancellationToken ct = default);
}
