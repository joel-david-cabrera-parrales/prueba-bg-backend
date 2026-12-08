namespace api.Features.Sales.Domain.Interfaces.Results;

public sealed record GetOrderByIdResult(
    int SerialId,
    Guid OrderId,
    string UserId,
    DateTime OrderDate,
    decimal Subtotal,
    decimal DiscountAmount,
    decimal TotalAmount,
    string Status,
    IEnumerable<OrderItemDto> Items
);

public sealed record OrderItemDto(
    Guid ProductId,
    string ProductName,
    int Quantity,
    decimal UnitPrice,
    decimal Subtotal
);
