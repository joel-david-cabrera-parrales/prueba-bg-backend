namespace api.Features.Sales.Domain.Interfaces.Commands;

using api.Features.Sales.Domain.ValueObjects;

public sealed record AddToCartCommand(UserId UserId, Guid ProductId, int Quantity);
