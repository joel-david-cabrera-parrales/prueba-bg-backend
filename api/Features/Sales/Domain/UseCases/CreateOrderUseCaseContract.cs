namespace api.Features.Sales.Domain.UseCases;

using api.Features.Sales.Domain.Interfaces.Commands;
using api.Features.Sales.Domain.Interfaces.Results;

public abstract class CreateOrderUseCaseContract
{
    public abstract Task<CreateOrderResult> ExecuteAsync(CreateOrderCommand command, CancellationToken ct = default);
}
