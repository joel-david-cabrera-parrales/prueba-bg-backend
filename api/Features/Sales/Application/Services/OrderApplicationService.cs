namespace api.Features.Sales.Application.Services;

using api.Features.Auth.Domain.UseCases;
using api.Features.Sales.Application.Contracts;
using api.Features.Sales.Domain.Interfaces.Commands;
using api.Features.Sales.Domain.Interfaces.Results;
using api.Features.Sales.Domain.UseCases;
using api.Features.Shared.Domain.Contracts;

public class OrderApplicationService : IOrderApplicationServiceBase
{
    private readonly GetUserByGuidUseCase _validateUserUseCase;
    private readonly GetCartUseCaseContract _getCartUseCase;
    private readonly ValidateStockUseCaseContract _validateStockUseCase;
    private readonly CreateOrderUseCaseContract _createOrderUseCase;
    private readonly DecreaseStockUseCaseContract _decreaseStockUseCase;
    private readonly ClearCartUseCaseContract _clearCartUseCase;
    private readonly GetOrdersUseCaseContract _getOrdersUseCase;
    private readonly GetOrderByIdUseCaseContract _getOrderByIdUseCase;
    private readonly UnitOfWork _unitOfWork;

    public OrderApplicationService(
        GetUserByGuidUseCase validateUserUseCase,
        GetCartUseCaseContract getCartUseCase,
        ValidateStockUseCaseContract validateStockUseCase,
        CreateOrderUseCaseContract createOrderUseCase,
        DecreaseStockUseCaseContract decreaseStockUseCase,
        ClearCartUseCaseContract clearCartUseCase,
        GetOrdersUseCaseContract getOrdersUseCase,
        GetOrderByIdUseCaseContract getOrderByIdUseCase,
        UnitOfWork unitOfWork)
    {
        _validateUserUseCase = validateUserUseCase;
        _getCartUseCase = getCartUseCase;
        _validateStockUseCase = validateStockUseCase;
        _createOrderUseCase = createOrderUseCase;
        _decreaseStockUseCase = decreaseStockUseCase;
        _clearCartUseCase = clearCartUseCase;
        _getOrdersUseCase = getOrdersUseCase;
        _getOrderByIdUseCase = getOrderByIdUseCase;
        _unitOfWork = unitOfWork;
    }

    public override async Task<CreateOrderResult> CreateOrderAsync(CreateOrderCommand command, CancellationToken ct = default)
    {
        return await _unitOfWork.ExecuteAsync(async () =>
        {
            // Paso 0: Validar que el usuario autenticado exista
            var user = await _validateUserUseCase.ExecuteAsync(command.UserId.Value, ct);
            if (user is null)
                throw new InvalidOperationException($"El usuario con ID {command.UserId.Value} no existe.");

            // Paso 1: Obtener carrito del usuario autenticado
            var cartResult = await _getCartUseCase.ExecuteAsync(new GetCartCommand(command.UserId), ct);
            if (cartResult.Items is null || !cartResult.Items.Any())
                throw new InvalidOperationException("El carrito está vacío.");

            var orderItems = cartResult.Items.Select(i => new CreateOrderItemCommand
            {
                ProductId = i.ProductId,
                ProductName = i.ProductName,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                Subtotal = i.Subtotal
            }).ToList();

            // Paso 2: Validar stock disponible para cada ítem del carrito
            await _validateStockUseCase.ExecuteAsync(new ValidateStockCommand(orderItems), ct);

            // Paso 3: Crear la orden y sus ítems
            var orderCommand = new CreateOrderCommand
            {
                UserId = command.UserId,
                Items = orderItems
            };
            var orderResult = await _createOrderUseCase.ExecuteAsync(orderCommand, ct);

            // Paso 4: Disminuir stock de los productos comprados
            await _decreaseStockUseCase.ExecuteAsync(new DecreaseStockCommand(orderItems), ct);

            // Paso 5: Vaciar carrito del usuario
            await _clearCartUseCase.ExecuteAsync(new ClearCartCommand(command.UserId), ct);

            return orderResult;
        }, ct);
    }

    public override async Task<IEnumerable<GetOrdersResult>> GetOrdersAsync(GetOrdersCommand command, CancellationToken ct = default) =>
        await _unitOfWork.ExecuteAsync(async () =>
        {
            var user = await _validateUserUseCase.ExecuteAsync(command.UserId.Value, ct);
            if (user is null)
                throw new InvalidOperationException($"El usuario con ID {command.UserId.Value} no existe.");

            return await _getOrdersUseCase.ExecuteAsync(command, ct);
        }, ct);

    public override async Task<GetOrderByIdResult> GetOrderByIdAsync(GetOrderByIdCommand command, CancellationToken ct = default) =>
        await _unitOfWork.ExecuteAsync(async () =>
        {
            var user = await _validateUserUseCase.ExecuteAsync(command.UserId.Value, ct);
            if (user is null)
                throw new InvalidOperationException($"El usuario con ID {command.UserId.Value} no existe.");

            return await _getOrderByIdUseCase.ExecuteAsync(command, ct);
        }, ct);
}
