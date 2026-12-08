namespace api.Features.Sales.Application.Contracts;

using api.Features.Sales.Domain.Interfaces.Commands;
using api.Features.Sales.Domain.Interfaces.Results;

public abstract class IOrderApplicationServiceBase
{
    public abstract Task<CreateOrderResult> CreateOrderAsync(CreateOrderCommand command, CancellationToken ct = default);
}
