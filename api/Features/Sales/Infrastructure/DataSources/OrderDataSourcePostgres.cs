namespace api.Features.Sales.Infrastructure.DataSources;

using api.Features.Sales.Domain.DataSources;
using api.Features.Sales.Domain.Entities;
using api.Features.Sales.Domain.ValueObjects;
using api.Features.Sales.Infrastructure.Mappers;
using api.Features.Sales.Infrastructure.Persistence;
using api.Features.Shared.Infrastructure.Persistence;
using api.Features.Shared.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

public class OrderDataSourcePostgres : IOrderDataSourceContract
{
    private readonly AppDbContext _context;
    private readonly TransactionContext _transactionContext;

    public OrderDataSourcePostgres(AppDbContext context, TransactionContext transactionContext)
    {
        _context = context;
        _transactionContext = transactionContext;
    }

    private AppDbContext Db => (_transactionContext.GetCurrentContext() as AppDbContext) ?? _context;

    public async Task<Order?> GetBySerialIdAsync(SerialId serialId, CancellationToken ct = default)
    {
        var orm = await Db.Orders.FirstOrDefaultAsync(x => x.SerialId == serialId.Value, ct);
        return orm is null ? null : OrderOrmMapper.ToDomain(orm);
    }

    public async Task<Order?> GetByOrderIdAsync(OrderId id, CancellationToken ct = default)
    {
        var orm = await Db.Orders.FirstOrDefaultAsync(x => x.Id == id.Value, ct);
        return orm is null ? null : OrderOrmMapper.ToDomain(orm);
    }

    public async Task<IEnumerable<Order>> GetByUserIdAsync(string userId, CancellationToken ct = default)
    {
        var orms = await Db.Orders.Where(x => x.UserId == userId).ToListAsync(ct);
        return orms.Select(OrderOrmMapper.ToDomain);
    }

    public async Task AddAsync(Order order, CancellationToken ct = default)
    {
        var orm = OrderOrmMapper.ToOrmEntity(order);
        await Db.Orders.AddAsync(orm, ct);
    }
}
