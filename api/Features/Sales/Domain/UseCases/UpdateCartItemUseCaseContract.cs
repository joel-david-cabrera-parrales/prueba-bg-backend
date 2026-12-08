namespace api.Features.Sales.Domain.UseCases;

using api.Features.Sales.Domain.Interfaces.Commands;
using api.Features.Sales.Domain.Interfaces.Results;

public abstract class UpdateCartItemUseCaseContract
{
    public abstract Task<UpdateCartItemResult> ExecuteAsync(UpdateCartItemCommand command, CancellationToken ct = default);
}
