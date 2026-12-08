namespace api.Features.Sales.Application.UseCases;

using api.Features.Sales.Domain.Entities;
using api.Features.Sales.Domain.Interfaces.Commands;
using api.Features.Sales.Domain.Interfaces.Results;
using api.Features.Sales.Domain.Repositories;
using api.Features.Sales.Domain.UseCases;
using api.Features.Sales.Domain.ValueObjects;

public class GetOrdersUseCaseImpl : GetOrdersUseCaseContract
{
    private readonly IOrderRepository _repository;

    public GetOrdersUseCaseImpl(IOrderRepository repository) =>
        _repository = repository;

    public override async Task<IEnumerable<GetOrdersResult>> ExecuteAsync(GetOrdersCommand command, CancellationToken ct = default)
    {
        var orders = await _repository.GetByUserIdAsync(command.UserId.Value.ToString(), ct);

        return orders.Select(o => new GetOrdersResult(
            o.SerialId?.Value ?? 0,
            o.Id.Value,
            o.OrderDate,
            o.Subtotal.Amount,
            o.DiscountAmount.Amount,
            o.TotalAmount.Amount,
            o.Status.ToString()
        ));
    }
}
