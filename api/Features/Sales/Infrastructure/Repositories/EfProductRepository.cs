namespace api.Features.Sales.Infrastructure.Repositories;

using api.Features.Sales.Domain.DataSources;
using api.Features.Sales.Domain.Entities;
using api.Features.Sales.Domain.Repositories;
using api.Features.Sales.Domain.ValueObjects;

public class EfProductRepository : IProductRepository
{
    private readonly IProductDataSourceContract _dataSource;

    public EfProductRepository(IProductDataSourceContract dataSource) =>
        _dataSource = dataSource;

    public Task<Product?> GetBySerialIdAsync(SerialId serialId, CancellationToken ct = default) =>
        _dataSource.GetBySerialIdAsync(serialId, ct);

    public Task<Product?> GetByProductIdAsync(ProductId id, CancellationToken ct = default) =>
        _dataSource.GetByProductIdAsync(id, ct);

    public Task<IEnumerable<Product>> GetAllAsync(CancellationToken ct = default) =>
        _dataSource.GetAllAsync(ct);

    public Task<(IEnumerable<Product> Items, int TotalCount)> GetPagedAsync(
        string? name,
        string? code,
        string? category,
        int page,
        int pageSize,
        CancellationToken ct = default) =>
        _dataSource.GetPagedAsync(name, code, category, page, pageSize, ct);

    public Task AddAsync(Product product, CancellationToken ct = default) =>
        _dataSource.AddAsync(product, ct);

    public Task UpdateAsync(Product product, CancellationToken ct = default) =>
        _dataSource.UpdateAsync(product, ct);
}
