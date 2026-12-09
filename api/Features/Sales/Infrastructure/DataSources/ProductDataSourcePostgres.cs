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

    public async Task<(IEnumerable<Product> Items, int TotalCount)> GetPagedAsync(
        string? name,
        string? code,
        string? category,
        int page,
        int pageSize,
        CancellationToken ct = default)
    {
        var query = Db.Products.AsNoTracking().Where(product => product.IsActive);

        if (!string.IsNullOrWhiteSpace(name))
        {
            var namePattern = $"%{name.Trim()}%";
            query = query.Where(product => EF.Functions.ILike(product.Name, namePattern));
        }

        if (!string.IsNullOrWhiteSpace(code))
        {
            var codeValue = code.Trim();
            query = query.Where(product => product.Code == codeValue);
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            var categoryPattern = $"%{category.Trim()}%";
            query = query.Where(product => EF.Functions.ILike(product.Category ?? string.Empty, categoryPattern));
        }

        var totalCount = await query.CountAsync(ct);
        var skip = (page - 1) * pageSize;

        var orms = await query
            .OrderBy(product => product.Name)
            .ThenBy(product => product.SerialId)
            .Skip(skip)
            .Take(pageSize)
            .ToListAsync(ct);

        return (orms.Select(ProductOrmMapper.ToDomain), totalCount);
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
