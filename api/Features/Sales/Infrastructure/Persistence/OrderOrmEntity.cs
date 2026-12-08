namespace api.Features.Sales.Infrastructure.Persistence;

public class OrderOrmEntity
{
    public int SerialId { get; set; }
    public Guid Id { get; set; }
    public string UserId { get; set; } = string.Empty;
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public decimal Subtotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public ICollection<OrderItemOrmEntity> Items { get; set; } = new List<OrderItemOrmEntity>();
}
