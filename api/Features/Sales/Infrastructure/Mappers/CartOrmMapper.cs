namespace api.Features.Sales.Infrastructure.Mappers;

using api.Features.Sales.Domain.Entities;
using api.Features.Sales.Domain.ValueObjects;
using api.Features.Sales.Infrastructure.Persistence;

public static class CartOrmMapper
{
    public static CartOrmEntity ToOrmEntity(Cart domain) => new()
    {
        Id = domain.Id,
        UserId = domain.UserId,
        CreatedAt = domain.CreatedAt,
        UpdatedAt = domain.UpdatedAt,
        Items = domain.Items.Select(CartItemOrmMapper.ToOrmEntity).ToList(),
    };

    public static Cart ToDomain(CartOrmEntity orm, IEnumerable<CartItem>? items = null) => Cart.FromPersistence(
        new SerialId(orm.SerialId),
        orm.Id,
        orm.UserId,
        items?.ToList() ?? new List<CartItem>(),
        orm.CreatedAt,
        orm.UpdatedAt
    );
}
