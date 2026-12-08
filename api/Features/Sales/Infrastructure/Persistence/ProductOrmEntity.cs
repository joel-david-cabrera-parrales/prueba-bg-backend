namespace api.Features.Sales.Infrastructure.Persistence;

public class ProductOrmEntity
{
    public int SerialId { get; set; }
    public Guid Id { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Stock { get; set; }
    public string Foto { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}
