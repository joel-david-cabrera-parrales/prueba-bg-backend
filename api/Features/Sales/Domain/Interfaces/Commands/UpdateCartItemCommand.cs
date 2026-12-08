namespace api.Features.Sales.Domain.Interfaces.Commands;

using api.Features.Sales.Domain.ValueObjects;

public sealed record UpdateCartItemCommand(UserId UserId, int ProductId, int Quantity);
