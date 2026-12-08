namespace api.Features.Sales.Domain.Entities;

using api.Features.Sales.Domain.ValueObjects;

public sealed class Order
{
    public SerialId? SerialId { get; private set; }
    public OrderId Id { get; private set; }
    public string UserId { get; private set; } = string.Empty;
    public DateTime OrderDate { get; private set; }
    public OrderStatus Status { get; private set; } = OrderStatus.Pending;
    public Money Subtotal { get; private set; } = Money.Zero;
    public Money DiscountAmount { get; private set; } = Money.Zero;
    public Money TotalAmount { get; private set; } = Money.Zero;
    public List<OrderItem> Items { get; private set; } = new();
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private Order() { }

    private Order(
        SerialId? serialId,
        OrderId id,
        string userId,
        DateTime orderDate,
        OrderStatus status,
        Money subtotal,
        Money discountAmount,
        Money totalAmount,
        List<OrderItem> items,
        DateTime createdAt,
        DateTime? updatedAt)
    {
        SerialId = serialId;
        Id = id;
        UserId = userId;
        OrderDate = orderDate;
        Status = status;
        Subtotal = subtotal;
        DiscountAmount = discountAmount;
        TotalAmount = totalAmount;
        Items = items;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    public static Order Create(
        OrderId id,
        string userId,
        Money subtotal,
        Money discountAmount,
        Money totalAmount,
        List<OrderItem> items)
        => new(null, id, userId, DateTime.UtcNow, OrderStatus.Pending, subtotal, discountAmount, totalAmount, items, DateTime.UtcNow, null);

    public static Order FromPersistence(
        SerialId serialId,
        OrderId id,
        string userId,
        DateTime orderDate,
        OrderStatus status,
        Money subtotal,
        Money discountAmount,
        Money totalAmount,
        List<OrderItem> items,
        DateTime createdAt,
        DateTime? updatedAt)
        => new(serialId, id, userId, orderDate, status, subtotal, discountAmount, totalAmount, items, createdAt, updatedAt);

    public void SetSerialId(SerialId serialId)
    {
        SerialId = serialId;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsCompleted()
    {
        Status = OrderStatus.Completed;
        UpdatedAt = DateTime.UtcNow;
    }

    public void CalculateTotals()
    {
        Subtotal = new Money(Items.Sum(i => i.Subtotal.Amount));
        DiscountAmount = Subtotal.Amount > 100m ? new Money(Subtotal.Amount * 0.10m) : Money.Zero;
        TotalAmount = new Money(Subtotal.Amount - DiscountAmount.Amount);
        UpdatedAt = DateTime.UtcNow;
    }
}
