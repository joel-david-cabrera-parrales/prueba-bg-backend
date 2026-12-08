namespace api.Features.Sales.Infrastructure.Mappers;

using api.Features.Sales.Domain.Entities;
using api.Features.Sales.Domain.ValueObjects;
using api.Features.Sales.Infrastructure.Persistence;

public static class OrderOrmMapper
{
    public static OrderOrmEntity ToOrmEntity(Order domain) => new()
    {
        Id = domain.Id.Value,
        UserId = domain.UserId,
        OrderDate = domain.OrderDate,
        Status = domain.Status.ToString(),
        Subtotal = domain.Subtotal.Amount,
        DiscountAmount = domain.DiscountAmount.Amount,
        TotalAmount = domain.TotalAmount.Amount,
        CreatedAt = domain.CreatedAt,
        UpdatedAt = domain.UpdatedAt,
        Items = domain.Items.Select(OrderItemOrmMapper.ToOrmEntity).ToList(),
    };

    public static Order ToDomain(OrderOrmEntity orm, IEnumerable<OrderItem>? items = null) => Order.FromPersistence(
        new SerialId(orm.SerialId),
        new OrderId(orm.Id),
        orm.UserId,
        orm.OrderDate,
        Enum.TryParse<OrderStatus>(orm.Status, true, out var status) ? status : OrderStatus.Pending,
        new Money(orm.Subtotal),
        new Money(orm.DiscountAmount),
        new Money(orm.TotalAmount),
        items?.ToList() ?? new List<OrderItem>(),
        orm.CreatedAt,
        orm.UpdatedAt
    );
}
