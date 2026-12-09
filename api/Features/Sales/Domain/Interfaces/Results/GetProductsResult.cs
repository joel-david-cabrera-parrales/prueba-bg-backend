namespace api.Features.Sales.Domain.Interfaces.Results;

public sealed record GetProductsResult(
    int SerialId,
    Guid Id,
    string Sku,
    string Code,
    string Name,
    string Category,
    decimal Price,
    int Stock,
    string Foto,
    bool IsActive
);

public sealed record PagedResult<T>(
    IEnumerable<T> Items,
    int TotalCount,
    int Page,
    int PageSize,
    int TotalPages
);
