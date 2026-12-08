namespace api.Features.Sales.Infrastructure.Repositories;

using api.Features.Sales.Domain.DataSources;
using api.Features.Sales.Domain.Entities;
using api.Features.Sales.Domain.Repositories;
using api.Features.Sales.Domain.ValueObjects;

public class EfCartRepository : ICartRepository
{
    private readonly ICartDataSourceContract _dataSource;

    public EfCartRepository(ICartDataSourceContract dataSource) =>
        _dataSource = dataSource;

    public Task<Cart?> GetByUserIdAsync(string userId, CancellationToken ct = default) =>
        _dataSource.GetByUserIdAsync(userId, ct);

    public Task AddAsync(Cart cart, CancellationToken ct = default) =>
        _dataSource.AddAsync(cart, ct);

    public Task UpdateAsync(Cart cart, CancellationToken ct = default) =>
        _dataSource.UpdateAsync(cart, ct);
}
