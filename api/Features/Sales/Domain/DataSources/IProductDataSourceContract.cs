namespace api.Features.Sales.Domain.DataSources;

using api.Features.Sales.Domain.Entities;
using api.Features.Sales.Domain.ValueObjects;

public interface IProductDataSourceContract
{
    Task<Product?> GetBySerialIdAsync(SerialId serialId, CancellationToken ct = default);
    Task<Product?> GetByProductIdAsync(ProductId id, CancellationToken ct = default);
    Task<IEnumerable<Product>> GetAllAsync(CancellationToken ct = default);
    Task<(IEnumerable<Product> Items, int TotalCount)> GetPagedAsync(
        string? name,
        string? code,
        string? category,
        int page,
        int pageSize,
        CancellationToken ct = default);
    Task AddAsync(Product product, CancellationToken ct = default);
    Task UpdateAsync(Product product, CancellationToken ct = default);
}
