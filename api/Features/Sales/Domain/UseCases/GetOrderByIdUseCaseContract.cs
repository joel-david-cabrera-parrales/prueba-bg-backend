namespace api.Features.Sales.Domain.UseCases;

using api.Features.Sales.Domain.Interfaces.Commands;
using api.Features.Sales.Domain.Interfaces.Results;

public abstract class GetOrderByIdUseCaseContract
{
    public abstract Task<GetOrderByIdResult> ExecuteAsync(GetOrderByIdCommand command, CancellationToken ct = default);
}
