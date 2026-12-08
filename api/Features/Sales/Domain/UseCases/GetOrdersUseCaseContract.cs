namespace api.Features.Sales.Domain.UseCases;

using api.Features.Sales.Domain.Interfaces.Commands;
using api.Features.Sales.Domain.Interfaces.Results;

public abstract class GetOrdersUseCaseContract
{
    public abstract Task<IEnumerable<GetOrdersResult>> ExecuteAsync(GetOrdersCommand command, CancellationToken ct = default);
}
