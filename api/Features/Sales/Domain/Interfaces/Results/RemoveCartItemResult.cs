namespace api.Features.Sales.Domain.Interfaces.Results;

public sealed record RemoveCartItemResult(
    int CartSerialId,
    Guid ProductId
);
