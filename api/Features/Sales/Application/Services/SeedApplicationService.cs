namespace api.Features.Sales.Application.Services;

using api.Features.Sales.Application.Contracts;
using api.Features.Sales.Domain.Interfaces.Commands;
using api.Features.Sales.Domain.Interfaces.Results;
using api.Features.Sales.Domain.UseCases;
using api.Features.Shared.Domain.Contracts;

public class SeedApplicationService : ISalesApplicationServiceBase
{
    private readonly SeedProductsUseCaseContract _seedUseCase;
    private readonly UnitOfWork _unitOfWork;

    public SeedApplicationService(SeedProductsUseCaseContract seedUseCase, UnitOfWork unitOfWork)
    {
        _seedUseCase = seedUseCase;
        _unitOfWork = unitOfWork;
    }

    public override async Task<SeedProductsResult> SeedProductsAsync(SeedProductsCommand command, CancellationToken ct = default) =>
        await _unitOfWork.ExecuteAsync(async () =>
            await _seedUseCase.ExecuteAsync(command, ct), ct);
}
