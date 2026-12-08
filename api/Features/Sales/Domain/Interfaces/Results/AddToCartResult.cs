namespace api.Features.Sales.Domain.Interfaces.Results;

public sealed record AddToCartResult(
    int CartSerialId,
    int ProductId,
    int Quantity,
    decimal Subtotal
);
