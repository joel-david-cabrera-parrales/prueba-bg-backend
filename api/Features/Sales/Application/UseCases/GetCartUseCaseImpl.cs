namespace api.Features.Sales.Application.UseCases;

using api.Features.Sales.Domain.Entities;
using api.Features.Sales.Domain.Exceptions;
using api.Features.Sales.Domain.Interfaces.Commands;
using api.Features.Sales.Domain.Interfaces.Results;
using api.Features.Sales.Domain.Repositories;
using api.Features.Sales.Domain.UseCases;
using api.Features.Sales.Domain.ValueObjects;

public class GetCartUseCaseImpl : GetCartUseCaseContract
{
    private readonly ICartRepository _repository;

    public GetCartUseCaseImpl(ICartRepository repository) =>
        _repository = repository;

    public override async Task<GetCartResult> ExecuteAsync(GetCartCommand command, CancellationToken ct = default)
    {
        var cart = await _repository.GetByUserIdAsync(command.UserId.Value.ToString(), ct)
            ?? throw new CartNotFoundException($"Carrito no encontrado para el usuario {command.UserId.Value}.");

        return new GetCartResult(
            cart.SerialId?.Value ?? 0,
            cart.Id,
            cart.UserId,
            cart.Items.Select(i => new CartItemDto(
                i.ProductId,
                i.ProductName,
                i.Quantity.Value,
                i.UnitPrice.Amount,
                i.Subtotal.Amount
            )),
            cart.CalculateTotal().Amount
        );
    }
}
