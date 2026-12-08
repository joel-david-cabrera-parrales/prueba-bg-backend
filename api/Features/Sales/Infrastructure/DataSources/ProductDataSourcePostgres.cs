namespace api.Features.Sales.Infrastructure.DataSources;

using api.Features.Sales.Domain.DataSources;
using api.Features.Sales.Domain.Entities;
using api.Features.Sales.Domain.ValueObjects;
using api.Features.Sales.Infrastructure.Mappers;
using api.Features.Sales.Infrastructure.Persistence;
using api.Features.Shared.Infrastructure.Persistence;
using api.Features.Shared.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

public class ProductDataSourcePostgres : IProductDataSourceContract
{
    private readonly AppDbContext _context;
    private readonly TransactionContext _transactionContext;

    public ProductDataSourcePostgres(AppDbContext context, TransactionContext transactionContext)
    {
        _context = context;
        _transactionContext = transactionContext;
    }

    private AppDbContext Db => (_transactionContext.GetCurrentContext() as AppDbContext) ?? _context;

    public async Task<Product?> GetBySerialIdAsync(SerialId serialId, CancellationToken ct = default)
    {
        var orm = await Db.Products.FirstOrDefaultAsync(x => x.SerialId == serialId.Value, ct);
        return orm is null ? null : ProductOrmMapper.ToDomain(orm);
    }

    public async Task<Product?> GetByProductIdAsync(ProductId id, CancellationToken ct = default)
    {
        var orm = await Db.Products.FirstOrDefaultAsync(x => x.Id == id.Value, ct);
        return orm is null ? null : ProductOrmMapper.ToDomain(orm);
    }

    public async Task<IEnumerable<Product>> GetAllAsync(CancellationToken ct = default)
    {
        var orms = await Db.Products.ToListAsync(ct);
        return orms.Select(ProductOrmMapper.ToDomain);
    }

    public async Task AddAsync(Product product, CancellationToken ct = default)
    {
        var orm = ProductOrmMapper.ToOrmEntity(product);
        await Db.Products.AddAsync(orm, ct);
    }

    public async Task UpdateAsync(Product product, CancellationToken ct = default)
    {
        if (product.SerialId is null) return;
        var orm = await Db.Products.FirstOrDefaultAsync(x => x.SerialId == product.SerialId.Value, ct);
        if (orm is null) return;
        orm.Stock = product.Stock.Value;
        orm.Foto = product.Foto.Value;
        orm.UpdatedAt = DateTime.UtcNow;
        Db.Products.Update(orm);
    }
}
