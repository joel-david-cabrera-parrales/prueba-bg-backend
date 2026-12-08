namespace api.Features.Sales.Domain.Events;

public sealed record OrderCreated(
    Guid OrderId,
    string UserId,
    decimal TotalAmount,
    DateTime OrderDate
);
