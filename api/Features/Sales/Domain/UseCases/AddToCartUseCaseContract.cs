namespace api.Features.Sales.Domain.UseCases;

using api.Features.Sales.Domain.Interfaces.Commands;
using api.Features.Sales.Domain.Interfaces.Results;

public abstract class AddToCartUseCaseContract
{
    public abstract Task<AddToCartResult> ExecuteAsync(AddToCartCommand command, CancellationToken ct = default);
}
