namespace api.Features.Sales.Domain.Interfaces.Commands;

using api.Features.Sales.Domain.ValueObjects;

public sealed record UpdateCartItemCommand(UserId UserId, Guid ProductId, int Quantity);
