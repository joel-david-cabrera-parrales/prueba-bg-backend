namespace api.Features.Sales.Infrastructure.DataSources;

using api.Features.Sales.Domain.DataSources;
using api.Features.Sales.Domain.Entities;
using api.Features.Sales.Infrastructure.Mappers;
using api.Features.Sales.Infrastructure.Persistence;
using api.Features.Shared.Infrastructure.Persistence;
using api.Features.Shared.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

public class CartDataSourcePostgres : ICartDataSourceContract
{
    private readonly AppDbContext _context;
    private readonly TransactionContext _transactionContext;

    public CartDataSourcePostgres(AppDbContext context, TransactionContext transactionContext)
    {
        _context = context;
        _transactionContext = transactionContext;
    }

    private AppDbContext Db => (_transactionContext.GetCurrentContext() as AppDbContext) ?? _context;

    public async Task<Cart?> GetByUserIdAsync(string userId, CancellationToken ct = default)
    {
        var orm = await Db.Carts
            .Include(cart => cart.Items)
            .FirstOrDefaultAsync(cart => cart.UserId == userId, ct);
        if (orm is null) return null;

        var items = orm.Items.Select(CartItemOrmMapper.ToDomain).ToList();
        return CartOrmMapper.ToDomain(orm, items);
    }

    public async Task AddAsync(Cart cart, CancellationToken ct = default)
    {
        var orm = CartOrmMapper.ToOrmEntity(cart);
        await Db.Carts.AddAsync(orm, ct);
    }

    public async Task UpdateAsync(Cart cart, CancellationToken ct = default)
    {
        if (cart.SerialId is null) return;
        var orm = await Db.Carts
            .Include(existingCart => existingCart.Items)
            .FirstOrDefaultAsync(existingCart => existingCart.SerialId == cart.SerialId.Value, ct);
        if (orm is null) return;

        orm.UserId = cart.UserId;
        orm.UpdatedAt = DateTime.UtcNow;

        var domainItemsById = cart.Items.ToDictionary(item => item.Id);
        foreach (var existingItem in orm.Items.ToList())
        {
            if (!domainItemsById.Remove(existingItem.Id, out var domainItem))
            {
                Db.CartItems.Remove(existingItem);
                orm.Items.Remove(existingItem);
                continue;
            }

            CartItemOrmMapper.UpdateOrmEntity(domainItem, existingItem);
        }

        foreach (var domainItem in domainItemsById.Values)
        {
            var newItem = CartItemOrmMapper.ToOrmEntity(domainItem);
            newItem.CartSerialId = orm.SerialId;
            orm.Items.Add(newItem);
            Db.CartItems.Add(newItem);
        }
    }
}
