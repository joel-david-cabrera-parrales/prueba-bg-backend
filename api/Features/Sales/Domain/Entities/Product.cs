namespace api.Features.Sales.Domain.Entities;

using api.Features.Sales.Domain.ValueObjects;

public sealed class Product
{
    public SerialId? SerialId { get; private set; }
    public ProductId Id { get; private set; }
    public Sku Sku { get; private set; }
    public string Code { get; private set; } = string.Empty;
    public string Name { get; private set; } = string.Empty;
    public string Category { get; private set; } = string.Empty;
    public Money Price { get; private set; } = Money.Zero;
    public Quantity Stock { get; private set; } = new Quantity(0);
    public FotoUrl Foto { get; private set; } = new(string.Empty);
    public bool IsActive { get; private set; } = true;
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private Product(
        SerialId? serialId,
        ProductId id,
        Sku sku,
        string code,
        string name,
        string category,
        Money price,
        Quantity stock,
        FotoUrl foto,
        bool isActive,
        DateTime createdAt,
        DateTime? updatedAt)
    {
        SerialId = serialId;
        Id = id;
        Sku = sku;
        Code = code;
        Name = name;
        Category = category;
        Price = price;
        Stock = stock;
        Foto = foto;
        IsActive = isActive;
        CreatedAt = createdAt;
        UpdatedAt = updatedAt;
    }

    public static Product Create(
        ProductId id,
        Sku sku,
        string code,
        string name,
        string category,
        Money price,
        Quantity stock,
        FotoUrl foto,
        bool isActive = true)
        => new(null, id, sku, code, name, category, price, stock, foto, isActive, DateTime.UtcNow, null);

    public static Product FromPersistence(
        SerialId serialId,
        ProductId id,
        Sku sku,
        string code,
        string name,
        string category,
        Money price,
        Quantity stock,
        FotoUrl foto,
        bool isActive,
        DateTime createdAt,
        DateTime? updatedAt)
        => new(serialId, id, sku, code, name, category, price, stock, foto, isActive, createdAt, updatedAt);

    public void SetSerialId(SerialId serialId)
    {
        SerialId = serialId;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateStock(Quantity newStock)
    {
        Stock = newStock;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdatePrice(Money newPrice)
    {
        Price = newPrice;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateFoto(FotoUrl newFoto)
    {
        Foto = newFoto;
        UpdatedAt = DateTime.UtcNow;
    }
}
