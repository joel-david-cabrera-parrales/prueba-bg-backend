namespace api.Features.Sales.Application.Services;

using api.Features.Auth.Domain.UseCases;
using api.Features.Sales.Application.Contracts;
using api.Features.Sales.Domain.Interfaces.Commands;
using api.Features.Sales.Domain.Interfaces.Results;
using api.Features.Sales.Domain.UseCases;
using api.Features.Shared.Domain.Contracts;

public class CartApplicationService : ICartApplicationServiceBase
{
    private readonly GetUserByGuidUseCase _validateUserUseCase;
    private readonly GetCartUseCaseContract _getCartUseCase;
    private readonly AddToCartUseCaseContract _addToCartUseCase;
    private readonly UpdateCartItemUseCaseContract _updateCartItemUseCase;
    private readonly RemoveCartItemUseCaseContract _removeCartItemUseCase;
    private readonly ClearCartUseCaseContract _clearCartUseCase;
    private readonly UnitOfWork _unitOfWork;

    public CartApplicationService(
        GetUserByGuidUseCase validateUserUseCase,
        GetCartUseCaseContract getCartUseCase,
        AddToCartUseCaseContract addToCartUseCase,
        UpdateCartItemUseCaseContract updateCartItemUseCase,
        RemoveCartItemUseCaseContract removeCartItemUseCase,
        ClearCartUseCaseContract clearCartUseCase,
        UnitOfWork unitOfWork)
    {
        _validateUserUseCase = validateUserUseCase;
        _getCartUseCase = getCartUseCase;
        _addToCartUseCase = addToCartUseCase;
        _updateCartItemUseCase = updateCartItemUseCase;
        _removeCartItemUseCase = removeCartItemUseCase;
        _clearCartUseCase = clearCartUseCase;
        _unitOfWork = unitOfWork;
    }

    public override async Task<GetCartResult> GetCartAsync(GetCartCommand command, CancellationToken ct = default) =>
        await _unitOfWork.ExecuteAsync(async () =>
        {
            var user = await _validateUserUseCase.ExecuteAsync(command.UserId.Value, ct);
            if (user is null)
                throw new InvalidOperationException($"El usuario con ID {command.UserId.Value} no existe.");

            return await _getCartUseCase.ExecuteAsync(command, ct);
        }, ct);

    public override async Task<AddToCartResult> AddToCartAsync(AddToCartCommand command, CancellationToken ct = default) =>
        await _unitOfWork.ExecuteAsync(async () =>
        {
            var user = await _validateUserUseCase.ExecuteAsync(command.UserId.Value, ct);
            if (user is null)
                throw new InvalidOperationException($"El usuario con ID {command.UserId.Value} no existe.");

            return await _addToCartUseCase.ExecuteAsync(command, ct);
        }, ct);

    public override async Task<UpdateCartItemResult> UpdateCartItemAsync(UpdateCartItemCommand command, CancellationToken ct = default) =>
        await _unitOfWork.ExecuteAsync(async () =>
        {
            var user = await _validateUserUseCase.ExecuteAsync(command.UserId.Value, ct);
            if (user is null)
                throw new InvalidOperationException($"El usuario con ID {command.UserId.Value} no existe.");

            return await _updateCartItemUseCase.ExecuteAsync(command, ct);
        }, ct);

    public override async Task<RemoveCartItemResult> RemoveCartItemAsync(RemoveCartItemCommand command, CancellationToken ct = default) =>
        await _unitOfWork.ExecuteAsync(async () =>
        {
            var user = await _validateUserUseCase.ExecuteAsync(command.UserId.Value, ct);
            if (user is null)
                throw new InvalidOperationException($"El usuario con ID {command.UserId.Value} no existe.");

            return await _removeCartItemUseCase.ExecuteAsync(command, ct);
        }, ct);

    public override async Task<ClearCartResult> ClearCartAsync(ClearCartCommand command, CancellationToken ct = default) =>
        await _unitOfWork.ExecuteAsync(async () =>
        {
            var user = await _validateUserUseCase.ExecuteAsync(command.UserId.Value, ct);
            if (user is null)
                throw new InvalidOperationException($"El usuario con ID {command.UserId.Value} no existe.");

            return await _clearCartUseCase.ExecuteAsync(command, ct);
        }, ct);
}
