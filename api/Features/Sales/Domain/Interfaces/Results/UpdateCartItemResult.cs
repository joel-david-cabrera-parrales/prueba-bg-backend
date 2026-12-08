namespace api.Features.Sales.Domain.Interfaces.Results;

public sealed record UpdateCartItemResult(
    int CartSerialId,
    Guid ProductId,
    int Quantity,
    decimal Subtotal
);
