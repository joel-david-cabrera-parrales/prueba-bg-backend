namespace api.Features.Sales.Application.UseCases;

using api.Features.Sales.Domain.DataSources;
using api.Features.Sales.Domain.Entities;
using api.Features.Sales.Domain.Interfaces.Commands;
using api.Features.Sales.Domain.Interfaces.Results;
using api.Features.Sales.Domain.UseCases;
using api.Features.Sales.Domain.ValueObjects;

public class SeedProductsUseCaseImpl : SeedProductsUseCaseContract
{
    private readonly IProductDataSourceContract _dataSource;

    public SeedProductsUseCaseImpl(IProductDataSourceContract dataSource) =>
        _dataSource = dataSource;

    public override async Task<SeedProductsResult> ExecuteAsync(SeedProductsCommand command, CancellationToken ct = default)
    {
        var count = command.Quantity <= 0 ? 20 : command.Quantity;
        var skus = new List<string>(count);
        var serialIds = new List<int>(count);

        for (int i = 1; i <= count; i++)
        {
            var sku = new Sku($"PROD-{i:D4}");
            var code = sku.Value;
            var foto = new FotoUrl($"https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=400&h=400&fit=crop&product={i}");
            var product = Product.Create(
                new ProductId(Guid.NewGuid()),
                sku,
                code,
                $"Producto {i}",
                "General",
                new Money(10 + (i % 50) * 5),
                new Quantity(100),
                foto
            );
            skus.Add(sku.Value);
            await _dataSource.AddAsync(product, ct);
        }

        return new SeedProductsResult(count, skus, serialIds);
    }
}
