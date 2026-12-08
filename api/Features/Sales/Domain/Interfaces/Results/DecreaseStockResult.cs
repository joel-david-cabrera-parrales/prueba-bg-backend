namespace api.Features.Sales.Domain.Interfaces.Results;

public sealed record DecreaseStockResult
{
    public bool Success { get; init; }
}
