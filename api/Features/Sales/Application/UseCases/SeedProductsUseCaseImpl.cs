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
        var count = command.Quantity <= 0 ? 60 : command.Quantity;
        var existingProducts = await _dataSource.GetAllAsync(ct);
        var existingSkus = new HashSet<string>(
            existingProducts.Select(product => product.Sku.Value),
            StringComparer.OrdinalIgnoreCase);
        var existingCodes = new HashSet<string>(
            existingProducts.Select(product => product.Code),
            StringComparer.OrdinalIgnoreCase);
        var skus = new List<string>(count);
        var serialIds = new List<int>(count);
        var createdCount = 0;

        var categories = new[]
        {
            "Calzado",
            "Ropa",
            "Electrónica",
            "Hogar",
            "Deportes",
            "Accesorios"
        };

        var productNames = new[]
        {
            "Zapatilla Urbana", "Camiseta Básica", "Audífonos Bluetooth", "Lámpara de Mesa",
            "Balón de Fútbol", "Mochila Casual", "Reloj Deportivo", "Pantalón Denim",
            "Teclado Inalámbrico", "Silla Ergonómica", "Botella Térmica", "Gorra Clásica",
            "Sudadera Ligera", "Mouse Gamer", "Cojín Decorativo", "Cuerda para Saltar",
            "Billetera Compacta", "Chaqueta Impermeable", "Cargador USB-C", "Tapete de Yoga"
        };

        var imageUrls = new[]
        {
            "https://images.unsplash.com/photo-1542291026-7eec264c27ff?w=400&h=400&fit=crop",
            "https://images.unsplash.com/photo-1521572163474-6864f9cf17ab?w=400&h=400&fit=crop",
            "https://images.unsplash.com/photo-1505740420928-5e560c06d30e?w=400&h=400&fit=crop",
            "https://images.unsplash.com/photo-1507473885765-e6ed057f782c?w=400&h=400&fit=crop",
            "https://images.unsplash.com/photo-1579952363873-27f3bade9f55?w=400&h=400&fit=crop",
            "https://images.unsplash.com/photo-1553062407-98eeb64c6a62?w=400&h=400&fit=crop"
        };

        for (int i = 1; i <= count; i++)
        {
            var sku = new Sku($"PROD-{i:D4}");
            var code = sku.Value;

            // Repeated seed requests skip products already present by SKU or code.
            if (existingSkus.Contains(sku.Value) || existingCodes.Contains(code))
                continue;

            var baseName = productNames[(i - 1) % productNames.Length];
            var category = categories[(i - 1) % categories.Length];
            var variant = ((i - 1) / productNames.Length) + 1;
            var name = variant == 1 ? baseName : $"{baseName} {variant}";
            var foto = new FotoUrl($"{imageUrls[(i - 1) % imageUrls.Length]}&sig={i}");
            var price = new Money(15 + ((i - 1) % 24) * 7);
            var stock = new Quantity(10 + ((i - 1) % 15) * 5);

            var product = Product.Create(
                new ProductId(Guid.NewGuid()),
                sku,
                code,
                name,
                category,
                price,
                stock,
                foto
            );

            skus.Add(sku.Value);
            existingSkus.Add(sku.Value);
            existingCodes.Add(code);
            createdCount++;
            await _dataSource.AddAsync(product, ct);
        }

        return new SeedProductsResult(createdCount, skus, serialIds);
    }
}
