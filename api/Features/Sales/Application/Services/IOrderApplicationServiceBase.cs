namespace api.Features.Sales.Application.Services;

using api.Features.Sales.Domain.Interfaces.Commands;
using api.Features.Sales.Domain.Interfaces.Results;

public abstract class IOrderApplicationServiceBase
{
    public abstract Task<CreateOrderResult> CreateOrderAsync(CreateOrderCommand command, CancellationToken ct = default);
}
