namespace api.Features.Sales.Application.UseCases;

using api.Features.Sales.Domain.Entities;
using api.Features.Sales.Domain.Exceptions;
using api.Features.Sales.Domain.Interfaces.Commands;
using api.Features.Sales.Domain.Interfaces.Results;
using api.Features.Sales.Domain.Repositories;
using api.Features.Sales.Domain.UseCases;
using api.Features.Sales.Domain.ValueObjects;

public class RemoveCartItemUseCaseImpl : RemoveCartItemUseCaseContract
{
    private readonly ICartRepository _repository;

    public RemoveCartItemUseCaseImpl(ICartRepository repository) =>
        _repository = repository;

    public override async Task<RemoveCartItemResult> ExecuteAsync(RemoveCartItemCommand command, CancellationToken ct = default)
    {
        var cart = await _repository.GetByUserIdAsync(command.UserId.Value.ToString(), ct)
            ?? throw new CartNotFoundException($"Carrito no encontrado para el usuario {command.UserId.Value}.");

        cart.RemoveItem(command.ProductId);
        await _repository.UpdateAsync(cart, ct);

        return new RemoveCartItemResult(cart.SerialId?.Value ?? 0, command.ProductId);
    }
}
