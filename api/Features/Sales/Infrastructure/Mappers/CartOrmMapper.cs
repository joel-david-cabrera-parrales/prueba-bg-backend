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
        UpdatedAt = domain.UpdatedAt
    };

    public static Cart ToDomain(CartOrmEntity orm) => Cart.Create(
        orm.Id,
        orm.UserId
    );
}
