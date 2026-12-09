namespace api.Features.Sales.Domain.Interfaces.Commands;

using api.Features.Sales.Domain.ValueObjects;

public sealed record GetProductsCommand(
    UserId UserId,
    string? Name,
    string? Code,
    string? Category,
    int Page = 1,
    int PageSize = 10);
