namespace api.Features.Sales.Application.UseCases;

using api.Features.Sales.Domain.Entities;
using api.Features.Sales.Domain.Exceptions;
using api.Features.Sales.Domain.Interfaces.Commands;
using api.Features.Sales.Domain.Interfaces.Results;
using api.Features.Sales.Domain.Repositories;
using api.Features.Sales.Domain.UseCases;
using api.Features.Sales.Domain.ValueObjects;

public class GetOrderByIdUseCaseImpl : GetOrderByIdUseCaseContract
{
    private readonly IOrderRepository _repository;

    public GetOrderByIdUseCaseImpl(IOrderRepository repository) =>
        _repository = repository;

    public override async Task<GetOrderByIdResult> ExecuteAsync(GetOrderByIdCommand command, CancellationToken ct = default)
    {
        var order = await _repository.GetBySerialIdAsync(new SerialId(command.SerialId), ct)
            ?? throw new OrderNotFoundException($"Orden con ID {command.SerialId} no encontrada.");

        if (order.UserId != command.UserId.Value.ToString())
            throw new OrderNotFoundException($"Orden con ID {command.SerialId} no encontrada.");

        return new GetOrderByIdResult(
            order.SerialId?.Value ?? 0,
            order.Id.Value,
            order.UserId,
            order.OrderDate,
            order.Subtotal.Amount,
            order.DiscountAmount.Amount,
            order.TotalAmount.Amount,
            order.Status.ToString(),
            order.Items.Select(i => new OrderItemDto(
                i.ProductId,
                i.ProductName,
                i.Quantity.Value,
                i.UnitPrice.Amount,
                i.Subtotal.Amount
            ))
        );
    }
}
