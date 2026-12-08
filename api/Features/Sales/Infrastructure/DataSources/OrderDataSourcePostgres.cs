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
        if (orm is null) return null;

        var itemOrms = await Db.OrderItems.Where(x => x.OrderSerialId == orm.SerialId).ToListAsync(ct);
        var items = itemOrms.Select(OrderItemOrmMapper.ToDomain).ToList();
        return OrderOrmMapper.ToDomain(orm, items);
    }

    public async Task<Order?> GetByOrderIdAsync(OrderId id, CancellationToken ct = default)
    {
        var orm = await Db.Orders.FirstOrDefaultAsync(x => x.Id == id.Value, ct);
        if (orm is null) return null;

        var itemOrms = await Db.OrderItems.Where(x => x.OrderSerialId == orm.SerialId).ToListAsync(ct);
        var items = itemOrms.Select(OrderItemOrmMapper.ToDomain).ToList();
        return OrderOrmMapper.ToDomain(orm, items);
    }

    public async Task<IEnumerable<Order>> GetByUserIdAsync(string userId, CancellationToken ct = default)
    {
        var orms = await Db.Orders.Where(x => x.UserId == userId).ToListAsync(ct);
        var result = new List<Order>();
        foreach (var orm in orms)
        {
            var itemOrms = await Db.OrderItems.Where(x => x.OrderSerialId == orm.SerialId).ToListAsync(ct);
            result.Add(OrderOrmMapper.ToDomain(orm, itemOrms.Select(OrderItemOrmMapper.ToDomain).ToList()));
        }
        return result;
    }

    public async Task AddAsync(Order order, CancellationToken ct = default)
    {
        var orm = OrderOrmMapper.ToOrmEntity(order);
        await Db.Orders.AddAsync(orm, ct);
    }
}
