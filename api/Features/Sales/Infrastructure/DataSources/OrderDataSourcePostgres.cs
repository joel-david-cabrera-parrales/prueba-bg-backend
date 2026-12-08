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
        var orm = await Db.Orders
            .Include(order => order.Items)
            .FirstOrDefaultAsync(order => order.SerialId == serialId.Value, ct);
        if (orm is null) return null;

        var items = orm.Items.Select(OrderItemOrmMapper.ToDomain).ToList();
        return OrderOrmMapper.ToDomain(orm, items);
    }

    public async Task<Order?> GetByOrderIdAsync(OrderId id, CancellationToken ct = default)
    {
        var orm = await Db.Orders
            .Include(order => order.Items)
            .FirstOrDefaultAsync(order => order.Id == id.Value, ct);
        if (orm is null) return null;

        var items = orm.Items.Select(OrderItemOrmMapper.ToDomain).ToList();
        return OrderOrmMapper.ToDomain(orm, items);
    }

    public async Task<IEnumerable<Order>> GetByUserIdAsync(string userId, CancellationToken ct = default)
    {
        var orms = await Db.Orders
            .Include(order => order.Items)
            .Where(order => order.UserId == userId)
            .ToListAsync(ct);

        return orms.Select(order =>
            OrderOrmMapper.ToDomain(order, order.Items.Select(OrderItemOrmMapper.ToDomain).ToList()));
    }

    public async Task AddAsync(Order order, CancellationToken ct = default)
    {
        var orm = OrderOrmMapper.ToOrmEntity(order);
        await Db.Orders.AddAsync(orm, ct);
        await Db.SaveChangesAsync(ct);
        order.SetSerialId(new SerialId(orm.SerialId));
    }
}
