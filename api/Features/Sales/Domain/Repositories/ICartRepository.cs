namespace api.Features.Sales.Domain.Repositories;

using api.Features.Sales.Domain.Entities;
using api.Features.Sales.Domain.ValueObjects;

public interface ICartRepository
{
    Task<Cart?> GetByUserIdAsync(string userId, CancellationToken ct = default);
    Task AddAsync(Cart cart, CancellationToken ct = default);
    Task UpdateAsync(Cart cart, CancellationToken ct = default);
}
