namespace api.Features.Sales.Domain.Entities;

using api.Features.Sales.Domain.ValueObjects;

public sealed class Cart
{
    public SerialId? SerialId { get; private set; }
    public Guid Id { get; private set; }
    public string UserId { get; private set; } = string.Empty;
    public List<CartItem> Items { get; private set; } = new();
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private Cart() { }

    private Cart(
        SerialId? serialId,
        Guid id,
        string userId,
        List<CartItem> items,
        DateTime createdAt,
        DateTime? updatedAt)
    {
        SerialId = serialId;
        Id = id;
        UserId = userId;
        Items = items;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    public static Cart Create(Guid id, string userId)
        => new(null, id, userId, new List<CartItem>(), DateTime.UtcNow, null);

    public static Cart FromPersistence(
        SerialId serialId,
        Guid id,
        string userId,
        List<CartItem> items,
        DateTime createdAt,
        DateTime? updatedAt)
        => new(serialId, id, userId, items, createdAt, updatedAt);

    public void SetSerialId(SerialId serialId)
    {
        SerialId = serialId;
        UpdatedAt = DateTime.UtcNow;
    }

    public void AddItem(Product product, Quantity quantity)
    {
        var existing = Items.FirstOrDefault(i => i.ProductId == product.Id.Value);
        if (existing is not null)
        {
            existing.UpdateQuantity(new Quantity(existing.Quantity.Value + quantity.Value));
        }
        else
        {
            Items.Add(CartItem.Create(
                Guid.NewGuid(),
                product.Id.Value,
                product.Name,
                product.Price,
                quantity
            ));
        }
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateItemQuantity(Guid productId, Quantity quantity)
    {
        var item = Items.FirstOrDefault(i => i.ProductId == productId);
        if (item is null)
            throw new KeyNotFoundException($"Producto {productId} no encontrado en el carrito.");
        item.UpdateQuantity(quantity);
        UpdatedAt = DateTime.UtcNow;
    }

    public void RemoveItem(Guid productId)
    {
        Items.RemoveAll(i => i.ProductId == productId);
        UpdatedAt = DateTime.UtcNow;
    }

    public void Clear()
    {
        Items.Clear();
        UpdatedAt = DateTime.UtcNow;
    }

    public Money CalculateTotal()
    {
        return new Money(Items.Sum(i => i.Subtotal.Amount));
    }
}
