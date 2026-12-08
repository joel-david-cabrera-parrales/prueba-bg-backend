namespace api.Features.Sales.Domain.Interfaces.Results;

public sealed record GetOrdersResult(
    int SerialId,
    Guid OrderId,
    DateTime OrderDate,
    decimal Subtotal,
    decimal DiscountAmount,
    decimal TotalAmount,
    string Status
);
