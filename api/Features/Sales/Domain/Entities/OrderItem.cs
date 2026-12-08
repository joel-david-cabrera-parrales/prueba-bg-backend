namespace api.Features.Sales.Domain.Entities;

using api.Features.Sales.Domain.ValueObjects;

public sealed class OrderItem
{
    public SerialId? SerialId { get; private set; }
    public Guid Id { get; private set; }
    public Guid ProductId { get; private set; }
    public string ProductName { get; private set; } = string.Empty;
    public Quantity Quantity { get; private set; } = new Quantity(0);
    public Money UnitPrice { get; private set; } = Money.Zero;
    public Money Subtotal => new Money(Quantity.Value * UnitPrice.Amount);

    private OrderItem() { }

    private OrderItem(
        SerialId? serialId,
        Guid id,
        Guid productId,
        string productName,
        Money unitPrice,
        Quantity quantity)
    {
        SerialId = serialId;
        Id = id;
        ProductId = productId;
        ProductName = productName;
        UnitPrice = unitPrice;
        Quantity = quantity;
    }

    public static OrderItem Create(
        Guid id,
        Guid productId,
        string productName,
        Money unitPrice,
        Quantity quantity)
        => new(null, id, productId, productName, unitPrice, quantity);

    public static OrderItem FromPersistence(
        SerialId serialId,
        Guid id,
        Guid productId,
        string productName,
        Money unitPrice,
        Quantity quantity)
        => new(serialId, id, productId, productName, unitPrice, quantity);

    public void SetSerialId(SerialId serialId)
    {
        SerialId = serialId;
    }
}
