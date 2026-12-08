namespace api.Features.Sales.Domain.UseCases;

using api.Features.Sales.Domain.Interfaces.Commands;
using api.Features.Sales.Domain.Interfaces.Results;

public abstract class GetCartUseCaseContract
{
    public abstract Task<GetCartResult> ExecuteAsync(GetCartCommand command, CancellationToken ct = default);
}
