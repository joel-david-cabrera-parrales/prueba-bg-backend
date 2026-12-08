namespace api.Features.Sales.Domain.Interfaces.Commands;

using api.Features.Sales.Domain.ValueObjects;

public sealed record GetOrderByIdCommand(UserId UserId, int SerialId);
