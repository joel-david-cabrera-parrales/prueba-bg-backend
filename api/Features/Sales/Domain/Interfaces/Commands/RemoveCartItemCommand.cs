namespace api.Features.Sales.Domain.Interfaces.Commands;

using api.Features.Sales.Domain.ValueObjects;

public sealed record RemoveCartItemCommand(UserId UserId, Guid ProductId);
