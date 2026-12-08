namespace api.Features.Sales.Domain.Interfaces.Results;

public sealed record UpdateCartItemResult(
    int CartSerialId,
    int ProductId,
    int Quantity,
    decimal Subtotal
);
