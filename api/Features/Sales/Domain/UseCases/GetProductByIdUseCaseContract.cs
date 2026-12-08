namespace api.Features.Sales.Domain.UseCases;

using api.Features.Sales.Domain.Interfaces.Commands;
using api.Features.Sales.Domain.Interfaces.Results;

public abstract class GetProductByIdUseCaseContract
{
    public abstract Task<GetProductByIdResult> ExecuteAsync(GetProductByIdCommand command, CancellationToken ct = default);
}
