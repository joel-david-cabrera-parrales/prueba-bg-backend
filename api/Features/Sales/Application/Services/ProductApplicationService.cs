namespace api.Features.Sales.Application.Services;

using api.Features.Auth.Domain.UseCases;
using api.Features.Sales.Application.Contracts;
using api.Features.Sales.Domain.Interfaces.Commands;
using api.Features.Sales.Domain.Interfaces.Results;
using api.Features.Sales.Domain.UseCases;
using api.Features.Shared.Domain.Contracts;

public class ProductApplicationService : IProductApplicationServiceBase
{
    private readonly GetUserByGuidUseCase _validateUserUseCase;
    private readonly GetProductsUseCaseContract _getProductsUseCase;
    private readonly GetProductByIdUseCaseContract _getProductByIdUseCase;
    private readonly UnitOfWork _unitOfWork;

    public ProductApplicationService(
        GetUserByGuidUseCase validateUserUseCase,
        GetProductsUseCaseContract getProductsUseCase,
        GetProductByIdUseCaseContract getProductByIdUseCase,
        UnitOfWork unitOfWork)
    {
        _validateUserUseCase = validateUserUseCase;
        _getProductsUseCase = getProductsUseCase;
        _getProductByIdUseCase = getProductByIdUseCase;
        _unitOfWork = unitOfWork;
    }

    public override async Task<IEnumerable<GetProductsResult>> GetProductsAsync(GetProductsCommand command, CancellationToken ct = default) =>
        await _unitOfWork.ExecuteAsync(async () =>
        {
            var user = await _validateUserUseCase.ExecuteAsync(command.UserId.Value, ct);
            if (user is null)
                throw new InvalidOperationException($"El usuario con ID {command.UserId.Value} no existe.");

            var result = await _getProductsUseCase.ExecuteAsync(command, ct);
            return new[] { result };
        }, ct);

    public override async Task<GetProductByIdResult> GetProductByIdAsync(GetProductByIdCommand command, CancellationToken ct = default) =>
        await _unitOfWork.ExecuteAsync(async () =>
        {
            var user = await _validateUserUseCase.ExecuteAsync(command.UserId.Value, ct);
            if (user is null)
                throw new InvalidOperationException($"El usuario con ID {command.UserId.Value} no existe.");

            return await _getProductByIdUseCase.ExecuteAsync(command, ct);
        }, ct);
}
