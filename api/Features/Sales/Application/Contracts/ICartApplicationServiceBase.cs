namespace api.Features.Sales.Application.Contracts;

using api.Features.Sales.Domain.Interfaces.Commands;
using api.Features.Sales.Domain.Interfaces.Results;

public abstract class ICartApplicationServiceBase
{
    public abstract Task<GetCartResult> GetCartAsync(GetCartCommand command, CancellationToken ct = default);
    public abstract Task<AddToCartResult> AddToCartAsync(AddToCartCommand command, CancellationToken ct = default);
    public abstract Task<UpdateCartItemResult> UpdateCartItemAsync(UpdateCartItemCommand command, CancellationToken ct = default);
    public abstract Task<RemoveCartItemResult> RemoveCartItemAsync(RemoveCartItemCommand command, CancellationToken ct = default);
    public abstract Task<ClearCartResult> ClearCartAsync(ClearCartCommand command, CancellationToken ct = default);
}
