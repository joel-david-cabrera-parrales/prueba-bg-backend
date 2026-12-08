namespace api.Features.Sales.Infrastructure.Mappers;

using api.Features.Sales.Domain.Entities;
using api.Features.Sales.Domain.ValueObjects;
using api.Features.Sales.Infrastructure.Persistence;

public static class OrderItemOrmMapper
{
    public static OrderItemOrmEntity ToOrmEntity(OrderItem domain) => new()
    {
        Id = domain.Id,
        ProductId = domain.ProductId,
        ProductName = domain.ProductName,
        Quantity = domain.Quantity.Value,
        UnitPrice = domain.UnitPrice.Amount,
        Subtotal = domain.Subtotal.Amount
    };

    public static OrderItem ToDomain(OrderItemOrmEntity orm) => OrderItem.FromPersistence(
        new SerialId(orm.SerialId),
        orm.Id,
        orm.ProductId,
        orm.ProductName,
        new Money(orm.UnitPrice),
        new Quantity(orm.Quantity)
    );
}
