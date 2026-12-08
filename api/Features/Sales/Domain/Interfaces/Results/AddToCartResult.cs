namespace api.Features.Sales.Domain.Interfaces.Results;

public sealed record AddToCartResult(
    int CartSerialId,
    Guid ProductId,
    int Quantity,
    decimal Subtotal
);
