namespace api.Features.Sales.Domain.Repositories;

using api.Features.Sales.Domain.Entities;
using api.Features.Sales.Domain.ValueObjects;

public interface IOrderRepository
{
    Task<Order?> GetBySerialIdAsync(SerialId serialId, CancellationToken ct = default);
    Task<Order?> GetByOrderIdAsync(OrderId id, CancellationToken ct = default);
    Task<IEnumerable<Order>> GetByUserIdAsync(string userId, CancellationToken ct = default);
    Task AddAsync(Order order, CancellationToken ct = default);
}
