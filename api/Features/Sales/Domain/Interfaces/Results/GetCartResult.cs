namespace api.Features.Sales.Domain.Interfaces.Results;

public sealed record GetCartResult(
    int SerialId,
    Guid Id,
    string UserId,
    IEnumerable<CartItemDto> Items,
    decimal Total
);

public sealed record CartItemDto(
    Guid ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal Subtotal
);
