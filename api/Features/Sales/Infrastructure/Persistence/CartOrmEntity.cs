namespace api.Features.Sales.Infrastructure.Persistence;

public class CartOrmEntity
{
    public int SerialId { get; set; }
    public Guid Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public ICollection<CartItemOrmEntity> Items { get; set; } = new List<CartItemOrmEntity>();
}
