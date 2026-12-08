namespace api.Features.Sales.Domain.Interfaces.Results;

using api.Features.Sales.Domain.ValueObjects;

public sealed record CreateOrderResult(
    int SerialId,
    Guid OrderId,
    UserId UserId,
    decimal Subtotal,
    decimal DiscountAmount,
    decimal TotalAmount,
    DateTime OrderDate,
    string Status
);
