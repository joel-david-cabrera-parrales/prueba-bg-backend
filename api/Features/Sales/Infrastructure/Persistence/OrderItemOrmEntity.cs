namespace api.Features.Sales.Infrastructure.Persistence;

public class OrderItemOrmEntity
{
    public int SerialId { get; set; }
    public Guid Id { get; set; }
    public int OrderSerialId { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Subtotal { get; set; }
}
