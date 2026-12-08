namespace api.Features.Sales.Domain.Interfaces.Commands;

public sealed record DecreaseStockCommand(IEnumerable<CreateOrderItemCommand> Items);
