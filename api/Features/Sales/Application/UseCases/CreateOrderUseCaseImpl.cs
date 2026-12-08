namespace api.Features.Sales.Application.UseCases;

using api.Features.Sales.Domain.Entities;
using api.Features.Sales.Domain.Exceptions;
using api.Features.Sales.Domain.Interfaces.Commands;
using api.Features.Sales.Domain.Interfaces.Results;
using api.Features.Sales.Domain.Repositories;
using api.Features.Sales.Domain.UseCases;
using api.Features.Sales.Domain.ValueObjects;

public class CreateOrderUseCaseImpl : CreateOrderUseCaseContract
{
    private readonly IOrderRepository _repository;

    public CreateOrderUseCaseImpl(IOrderRepository repository) =>
        _repository = repository;

    public override async Task<CreateOrderResult> ExecuteAsync(CreateOrderCommand command, CancellationToken ct = default)
    {
        if (command.Items is null || !command.Items.Any())
            throw new InvalidOperationException("La orden debe contener al menos un ítem.");

        var orderItems = command.Items.Select(item => OrderItem.Create(
            Guid.NewGuid(),
            item.ProductId,
            item.ProductName,
            new Money(item.UnitPrice),
            new Quantity(item.Quantity)
        )).ToList();

        var order = Order.Create(
            new OrderId(Guid.NewGuid()),
            command.UserId.Value.ToString(),
            new Money(command.Items.Sum(i => i.Subtotal)),
            new Money(0),
            new Money(command.Items.Sum(i => i.Subtotal)),
            orderItems
        );

        order.CalculateTotals();

        await _repository.AddAsync(order, ct);

        return new CreateOrderResult(
            order.SerialId?.Value ?? 0,
            order.Id.Value,
            command.UserId,
            order.Subtotal.Amount,
            order.DiscountAmount.Amount,
            order.TotalAmount.Amount,
            order.OrderDate,
            order.Status.ToString()
        );
    }
}
