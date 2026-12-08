namespace api.Features.Sales.Infrastructure.Mappers;

using api.Features.Sales.Domain.Entities;
using api.Features.Sales.Domain.ValueObjects;
using api.Features.Sales.Infrastructure.Persistence;

public static class CartItemOrmMapper
{
    public static CartItemOrmEntity ToOrmEntity(CartItem domain) => new()
    {
        Id = domain.Id,
        ProductId = domain.ProductId,
        ProductName = domain.ProductName,
        Quantity = domain.Quantity.Value,
        UnitPrice = domain.UnitPrice.Amount,
        Subtotal = domain.Subtotal.Amount
    };

    public static void UpdateOrmEntity(CartItem domain, CartItemOrmEntity orm)
    {
        orm.ProductId = domain.ProductId;
        orm.ProductName = domain.ProductName;
        orm.Quantity = domain.Quantity.Value;
        orm.UnitPrice = domain.UnitPrice.Amount;
        orm.Subtotal = domain.Subtotal.Amount;
    }

    public static CartItem ToDomain(CartItemOrmEntity orm) => CartItem.FromPersistence(
        new SerialId(orm.SerialId),
        orm.Id,
        orm.ProductId,
        orm.ProductName,
        new Money(orm.UnitPrice),
        new Quantity(orm.Quantity)
    );
}
