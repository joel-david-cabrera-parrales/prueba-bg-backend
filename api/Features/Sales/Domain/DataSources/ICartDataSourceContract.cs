namespace api.Features.Sales.Domain.DataSources;

using api.Features.Sales.Domain.Entities;
using api.Features.Sales.Domain.ValueObjects;

public interface ICartDataSourceContract
{
    Task<Cart?> GetByUserIdAsync(string userId, CancellationToken ct = default);
    Task AddAsync(Cart cart, CancellationToken ct = default);
    Task UpdateAsync(Cart cart, CancellationToken ct = default);
}
