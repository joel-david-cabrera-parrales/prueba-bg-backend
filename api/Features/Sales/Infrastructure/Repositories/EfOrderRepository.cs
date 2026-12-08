namespace api.Features.Sales.Infrastructure.Repositories;

using api.Features.Sales.Domain.DataSources;
using api.Features.Sales.Domain.Entities;
using api.Features.Sales.Domain.Repositories;
using api.Features.Sales.Domain.ValueObjects;

public class EfOrderRepository : IOrderRepository
{
    private readonly IOrderDataSourceContract _dataSource;

    public EfOrderRepository(IOrderDataSourceContract dataSource) =>
        _dataSource = dataSource;

    public Task<Order?> GetBySerialIdAsync(SerialId serialId, CancellationToken ct = default) =>
        _dataSource.GetBySerialIdAsync(serialId, ct);

    public Task<Order?> GetByOrderIdAsync(OrderId id, CancellationToken ct = default) =>
        _dataSource.GetByOrderIdAsync(id, ct);

    public Task<IEnumerable<Order>> GetByUserIdAsync(string userId, CancellationToken ct = default) =>
        _dataSource.GetByUserIdAsync(userId, ct);

    public Task AddAsync(Order order, CancellationToken ct = default) =>
        _dataSource.AddAsync(order, ct);
}
