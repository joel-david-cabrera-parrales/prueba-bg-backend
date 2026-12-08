namespace api.Features.Sales.Application.Contracts;

using System.Collections.Generic;
using api.Features.Sales.Domain.Interfaces.Commands;
using api.Features.Sales.Domain.Interfaces.Results;

public abstract class IOrderApplicationServiceBase
{
    public abstract Task<CreateOrderResult> CreateOrderAsync(CreateOrderCommand command, CancellationToken ct = default);
    public abstract Task<IEnumerable<GetOrdersResult>> GetOrdersAsync(GetOrdersCommand command, CancellationToken ct = default);
    public abstract Task<GetOrderByIdResult> GetOrderByIdAsync(GetOrderByIdCommand command, CancellationToken ct = default);
}
