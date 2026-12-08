namespace api.Features.Sales.Infrastructure.Mappers;

using api.Features.Sales.Domain.Entities;
using api.Features.Sales.Domain.ValueObjects;
using api.Features.Sales.Infrastructure.Persistence;

public static class ProductOrmMapper
{
    public static ProductOrmEntity ToOrmEntity(Product domain) => new()
    {
        Id = domain.Id.Value,
        Sku = domain.Sku.Value,
        Code = domain.Code,
        Name = domain.Name,
        Category = domain.Category,
        Price = domain.Price.Amount,
        Stock = domain.Stock.Value,
        Foto = domain.Foto.Value,
        IsActive = domain.IsActive,
        CreatedAt = domain.CreatedAt,
        UpdatedAt = domain.UpdatedAt
    };

    public static Product ToDomain(ProductOrmEntity orm) => Product.FromPersistence(
        new SerialId(orm.SerialId),
        new ProductId(orm.Id),
        new Sku(orm.Sku),
        orm.Code,
        orm.Name,
        orm.Category,
        new Money(orm.Price),
        new Quantity(orm.Stock),
        new FotoUrl(orm.Foto),
        orm.IsActive,
        orm.CreatedAt,
        orm.UpdatedAt
    );
}
