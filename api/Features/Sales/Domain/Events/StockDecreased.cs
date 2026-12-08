namespace api.Features.Sales.Domain.Events;

public sealed record StockDecreased(
    Guid ProductId,
    int QuantityDecreased
);
