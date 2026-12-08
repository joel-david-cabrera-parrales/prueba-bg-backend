namespace api.Features.Sales.Domain.Interfaces.Results;

public sealed record ValidateStockResult
{
    public bool IsValid { get; init; }
    public IEnumerable<string> Errors { get; init; } = Enumerable.Empty<string>();
}
