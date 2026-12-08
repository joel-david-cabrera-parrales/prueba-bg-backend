namespace api.Features.Sales.Domain.Interfaces.Commands;

public sealed record ValidateStockCommand(IEnumerable<CreateOrderItemCommand> Items);
