namespace api.Features.Sales.Domain.Interfaces.Results;

public sealed record SeedProductsResult(int CreatedCount, IEnumerable<string> Skus, IEnumerable<int> SerialIds);
